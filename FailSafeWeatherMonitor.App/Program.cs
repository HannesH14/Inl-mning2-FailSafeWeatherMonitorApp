using Spectre.Console;

namespace FailSafeWeatherMonitor;

public class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]FailSafe WeatherMonitor[/]")
                    .AddChoices(
                        "Importera historisk data från fil",
                        "Hämta live-data från API",
                        "Visa väderstatistik",
                        "Avsluta"
                    ));
            try
            {
                switch (choice)
                {
                    case "Importera historisk data från fil":
                        WeatherJson jsonService = new WeatherJson();
                        var (imported, rejected) = jsonService.ReadJson();
                        AnsiConsole.WriteLine($"{imported} rader importerade, {rejected} rader förkastade ");
                        break;

                    case "Hämta live-data från API":
                        WeatherApi apiService = new WeatherApi();
                        apiService.GetWeather();
                        break;

                    case "Visa väderstatistik":
                        WeatherStatistics statisticsService = new WeatherStatistics();
                        statisticsService.ShowStatistics();
                        break;

                    case "Avsluta":
                        running = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Något gick fel: {Markup.Escape(ex.Message)}[/]");
            }
            if (running)
            {
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine("[grey]Tryck på valfri tangent för att gå tillbaka till menyn...[/]");
                Console.ReadKey();
            }
        }
    }
}


