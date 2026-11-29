using System.Text.Json.Serialization;

namespace FailSafeWeatherMonitor.Core.Models;

public class WeatherResponse
{
    [JsonPropertyName("hourly")]
    public HourlyWeather? Hourly { get; set; }
}
public class HourlyWeather
{
    [JsonPropertyName("time")]
    public string[]? Time { get; set; }

    [JsonPropertyName("temperature_2m")]
    public double[]? Temperature { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public double[]? Humidity { get; set; }
}