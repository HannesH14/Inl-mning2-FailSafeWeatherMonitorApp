using System.Globalization;
using FailSafeWeatherMonitor.Core.Models;
using FailSafeWeatherMonitor.Data;
using System.Text.Json;
using Spectre.Console;

namespace FailSafeWeatherMonitor;

public class WeatherApi
{
    private static readonly HttpClient Client = new();
    public void GetWeather()
    {
        try
        {
            string url = "https://api.open-meteo.com/v1/forecast?latitude=57.6832&longitude=11.9511&hourly=temperature_2m,relative_humidity_2m&timezone=Europe%2FStockholm";

            HttpResponseMessage response = Client.GetAsync(url).Result;
            response.EnsureSuccessStatusCode();
            string json = response.Content.ReadAsStringAsync().Result;

            WeatherResponse? weatherResponse = JsonSerializer.Deserialize<WeatherResponse>(json);

            if (weatherResponse?.Hourly?.Temperature == null ||
                 weatherResponse.Hourly.Humidity == null ||
                 weatherResponse.Hourly.Time == null)
            {
                Console.WriteLine("Kunde inte läsa väderdata.");
                return;
            }
            var temperatures = weatherResponse.Hourly.Temperature;
            var humidity = weatherResponse.Hourly.Humidity;
            var times = weatherResponse.Hourly.Time;



            DateTime now = DateTime.Now;
            DateTime currentHour = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);

            int index = -1;

            for (int i = 0; i < times.Length; i++)
            {
                DateTime time = DateTime.Parse(times[i], CultureInfo.InvariantCulture);
                if (time == currentHour)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                Console.WriteLine("Kunde inte hitta väderdata.");
                return;
            }

            WeatherDataPoint weatherData = new WeatherDataPoint
            {
                StationName = "Göteborg",
                Timestamp = currentHour,
                Temperature = temperatures[index],
                Humidity = humidity[index],
                DataSource = "API"
            };

            using var db = new FailSafeWeatherMonitorDbContext();

            bool exists = db.WeatherDataPoints.Any(x =>
                x.StationName == weatherData.StationName &&
                x.Timestamp == weatherData.Timestamp);


            if (!exists)
            {
                db.WeatherDataPoints.Add(weatherData);
                db.SaveChanges();
                Console.WriteLine("Ny väderdata har lagts till.");
            }
            else
            {
                Console.WriteLine("Väderdata för denna tidpunkt finns redan i databasen.");
            }



            AnsiConsole.MarkupLine($"[green]Väderdata för Göteborg[/]");
            AnsiConsole.MarkupLine($"Tid: {weatherData.Timestamp}");
            AnsiConsole.MarkupLine($"Temperatur: {weatherData.Temperature} °C");
            AnsiConsole.MarkupLine($"Luftfuktighet: {weatherData.Humidity} %\n\n");
        }
        catch
        {
            Console.WriteLine($"Kunde inte hämta väderdata");
        }
    }
}
