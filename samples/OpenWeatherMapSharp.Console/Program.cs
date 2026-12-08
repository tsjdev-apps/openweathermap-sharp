using OpenWeatherMapSharp;
using OpenWeatherMapSharp.ConsoleSample;
using OpenWeatherMapSharp.Models;
using OpenWeatherMapSharp.Models.Enums;
using Spectre.Console;

// == HEADER ==
Grid headerGrid = new();
headerGrid.AddColumn();
headerGrid.AddRow(new FigletText("OpenWeatherMap").Centered().Color(Color.Red));
AnsiConsole.Write(headerGrid);

string? openWeatherMapApiKey = Environment.GetEnvironmentVariable("OPENWEATHERMAPAPIKEY");
if (string.IsNullOrWhiteSpace(openWeatherMapApiKey))
{
    openWeatherMapApiKey = AnsiConsole.Prompt(
        new TextPrompt<string>("[white]Enter your[/] [red]OpenWeatherMap API key[/][white]:[/]")
            .Secret()
            .Validate(value => string.IsNullOrWhiteSpace(value)
                ? ValidationResult.Error("[red]The API key must not be empty.[/]")
                : ValidationResult.Success()));
}

// == ASK FOR CITY ==
AnsiConsole.WriteLine();
string cityName = AnsiConsole.Prompt(
    new TextPrompt<string>("[white]Insert the name of the[/] [red]city[/][white]?[/]")
        .Validate(value => string.IsNullOrWhiteSpace(value)
            ? ValidationResult.Error("[red]The city must not be empty.[/]")
            : ValidationResult.Success()));
AnsiConsole.WriteLine();

// == INIT SERVICE ==
OpenWeatherMapService openWeatherMapService = new(openWeatherMapApiKey);

// == GEOCODE ==
OpenWeatherMapServiceResponse<List<GeocodeInfo>> geolocationResponse 
    = await openWeatherMapService.GetLocationByNameAsync(cityName);

if (!geolocationResponse.IsSuccess || geolocationResponse.Response?.FirstOrDefault() is not GeocodeInfo geolocation)
{
    AnsiConsole.MarkupLine("[bold red]Unfortunately I can't recognize the city. Please try again.[/]");
    return;
}

// == WEATHER ==
OpenWeatherMapServiceResponse<WeatherRoot> weatherResponse 
    = await openWeatherMapService.GetWeatherAsync(
        geolocation.Latitude,
        geolocation.Longitude,
        unit: Unit.Metric);

if (!weatherResponse.IsSuccess || weatherResponse.Response is not WeatherRoot weatherRoot
    || weatherRoot.MainWeather is null || weatherRoot.Coordinates is null)
{
    AnsiConsole.MarkupLine("[bold red]Unfortunately I can't retrieve weather data. Please try again.[/]");
    return;
}

// == LOCATION PANEL ==
AnsiConsole.Write(SampleDisplay.CreateLocationPanel(weatherRoot, geolocation));

// == WEATHER PANEL ==
AnsiConsole.Write(SampleDisplay.CreateWeatherPanel(weatherRoot));

// == AIR POLLUTION ==
OpenWeatherMapServiceResponse<AirPollutionRoot> airPollutionResponse
    = await openWeatherMapService.GetAirPollutionAsync(geolocation.Latitude, geolocation.Longitude);

if (!airPollutionResponse.IsSuccess || airPollutionResponse.Response is not AirPollutionRoot airQuality
    || airQuality.Entries is not { Count: > 0 } entries
    || entries[0] is not AirPollutionEntry pollution
    || pollution.AQI is not AirPollutionIndex aqi
    || pollution.Components is not AirPollutionComponents components)
{
    AnsiConsole.MarkupLine("[bold red]Unfortunately I can't retrieve air pollution data. Please try again.[/]");
    return;
}

// Map AQI to meaning
string GetAqiMeaning(int aqi) => aqi switch
{
    1 => "[green]Good[/]",
    2 => "[yellow]Fair[/]",
    3 => "[orange1]Moderate[/]",
    4 => "[red]Poor[/]",
    5 => "[maroon]Very Poor[/]",
    _ => "[grey]Unknown[/]"
};

// == AIR POLLUTION PANEL ==
List<Markup> pollutionMarkupList =
[
    new($"[red]Air Quality Index (AQI): [/]{aqi.Index} ({GetAqiMeaning(aqi.Index)})"),
    new("-----"),
    new($"[red]PM2.5: [/]{components.FineParticlesMatter:0.00} µg/m³"),
    new($"[red]PM10: [/]{components.CoarseParticulateMatter:0.00} µg/m³"),
    new($"[red]O₃ (Ozone): [/]{components.Ozone:0.00} µg/m³"),
    new($"[red]NO₂ (Nitrogen Dioxide): [/]{components.NitrogenDioxide:0.00} µg/m³"),
    new($"[red]SO₂ (Sulfur Dioxide): [/]{components.SulfurDioxide:0.00} µg/m³"),
    new($"[red]CO (Carbon Monoxide): [/]{components.CarbonMonoxide:0.00} µg/m³"),
    new($"[red]NH₃ (Ammonia): [/]{components.Ammonia:0.00} µg/m³")
];

Panel pollutionPanel = new(new Rows(pollutionMarkupList))
{
    Header = new PanelHeader("Air Pollution"),
    Width = 120
};
AnsiConsole.Write(pollutionPanel);


Console.ReadLine();
