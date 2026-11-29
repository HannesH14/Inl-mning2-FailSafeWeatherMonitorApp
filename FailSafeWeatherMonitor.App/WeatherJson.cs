using System.Globalization;
using System.Text.Json;
using FailSafeWeatherMonitor.Core.Models;
using FailSafeWeatherMonitor.Data;

namespace FailSafeWeatherMonitor;

public class WeatherJson
{
    public (int Imported, int Rejected) ReadJson()
    {
        int imported = 0;
        int rejected = 0;
        string filePath = Path.Combine("DataFiles", "Väderdata i JSON-format.json");
        string logPath = Path.Combine("DataFiles", "bad_data.log");

        Directory.CreateDirectory("DataFiles");
        File.WriteAllText(logPath, "");

        JsonDocument jsonDocument;

        try
        {
            string jsonData = File.ReadAllText(filePath);
            jsonDocument = JsonDocument.Parse(jsonData);
        }
        catch (Exception)
        {
            Console.WriteLine("Kunde inte läsa väderdata från filen.");
            return (imported, rejected);
        }


        JsonElement root = jsonDocument.RootElement;

        if (root.ValueKind != JsonValueKind.Array)
        {
            Console.WriteLine("Filen har fel format.");
            return (imported, rejected);
        }

        using var db = new FailSafeWeatherMonitorDbContext();

        foreach (JsonElement element in root.EnumerateArray())
        {
            string rawLine = JsonSerializer.Serialize(element);

            if (element.ValueKind != JsonValueKind.Object ||
                !element.TryGetProperty("StationName", out JsonElement stationNameElement) ||
                !element.TryGetProperty("Timestamp", out JsonElement timestampElement) ||
                !element.TryGetProperty("Temperature", out JsonElement temperatureElement) ||
                !element.TryGetProperty("Humidity", out JsonElement humidityElement))
            {
                File.AppendAllText(logPath, rawLine + Environment.NewLine);
                rejected++;
                continue;
            }
            string stationName = stationNameElement.ToString();

            bool validStationName = !string.IsNullOrWhiteSpace(stationName);

            bool validTimestamp = DateTime.TryParse(
               timestampElement.ToString(),
               CultureInfo.InvariantCulture,
               DateTimeStyles.None,
               out DateTime timestampValue);

            bool validTemperature = double.TryParse(
                temperatureElement.ToString(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double temperatureValue);


            bool validHumidity = double.TryParse(
                humidityElement.ToString(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double humidityValue);

            if (!validStationName ||
                !validTimestamp ||
                !validTemperature ||
                !validHumidity ||
                temperatureValue < -50 ||
                temperatureValue > 60 ||
                humidityValue < 0 ||
                humidityValue > 100)
            {
                File.AppendAllText(logPath, rawLine + Environment.NewLine);
                rejected++;
                continue;
            }

            bool exists = db.WeatherDataPoints.Any(x =>
                x.StationName == stationName &&
                x.Timestamp == timestampValue);


            if (!exists)
            {
                WeatherDataPoint weatherData = new WeatherDataPoint
                {
                    StationName = stationName,
                    Timestamp = timestampValue,
                    Temperature = temperatureValue,
                    Humidity = humidityValue,
                    DataSource = "JSON-File"
                };



                db.WeatherDataPoints.Add(weatherData);
                db.SaveChanges();
                imported++;

                Console.WriteLine($" DataSource: JSON-File | {stationName} | {timestampValue} | {temperatureValue} °C | {humidityValue} %");
            }
        }
        
        return (imported, rejected);
    }

}