using Spectre.Console;
using FailSafeWeatherMonitor.Data;

namespace FailSafeWeatherMonitor;

internal class WeatherStatistics
{
    public void ShowStatistics()
    {
        using var db = new FailSafeWeatherMonitorDbContext();

        var stations = db.WeatherDataPoints
            .Select(x => x.StationName)
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        if (stations.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]Ingen väderdata finns i databasen.[/]");
            return;
        }

        string selectedStation = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[green]Välj en väderstation:[/]")
                .AddChoices(stations));

        var measurements = db.WeatherDataPoints
            .Where(x => x.StationName == selectedStation)
            .OrderBy(x => x.Timestamp)
            .ToList();

        AnsiConsole.MarkupLine($"[green]Väderstatistik för {Markup.Escape(selectedStation)}[/]");

        Table table = new Table();

        table.AddColumn("Tid");
        table.AddColumn("Temperatur");
        table.AddColumn("Luftfuktighet");

        foreach (var measurement in measurements)
        {
            table.AddRow(
                measurement.Timestamp.ToString(),
                $"{measurement.Temperature} °C",
                $"{measurement.Humidity} %");
        }

        AnsiConsole.Write(table);


        double maxTemperature = measurements.Max(x => x.Temperature);
        double minTemperature = measurements.Min(x => x.Temperature);
        double averageTemperature = measurements.Average(x => x.Temperature);

        AnsiConsole.WriteLine("");
        AnsiConsole.MarkupLine("[green]Temperaturstatistik[/]");
        AnsiConsole.WriteLine($"Högsta temperatur: {maxTemperature} °C");
        AnsiConsole.WriteLine($"Lägsta temperatur: {minTemperature} °C");
        AnsiConsole.WriteLine($"Medeltemperatur: {averageTemperature:F1} °C");
    }
}

