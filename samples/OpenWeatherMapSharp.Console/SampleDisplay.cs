using OpenWeatherMapSharp.Models;
using Spectre.Console;

namespace OpenWeatherMapSharp.ConsoleSample;

/// <summary>
/// Builds the sample's location and weather panels without treating API values as markup.
/// Missing optional fields are displayed explicitly, including the bracketed fallback text.
/// Keeping panel construction separate from network access allows rendering regression tests.
/// </summary>
public static class SampleDisplay
{
    /// <summary>
    /// Builds a location panel with escaped names, country, and optional state information.
    /// </summary>
    /// <param name="weather">Weather containing the location's coordinates and optional name.</param>
    /// <param name="location">The geocoding result with country and optional state metadata.</param>
    /// <returns>A panel that can be rendered by any Spectre console.</returns>
    /// <exception cref="ArgumentException">The weather response has no coordinates.</exception>
    public static Panel CreateLocationPanel(WeatherRoot weather, GeocodeInfo location)
    {
        Coordinates coordinates = weather.Coordinates
            ?? throw new ArgumentException("Location coordinates are missing.", nameof(weather));

        return new Panel(new Rows(new List<Markup>
        {
            new($"[red]City: [/]{Escape(weather.Name)}"),
            new($"[red]Latitude: [/]{coordinates.Latitude:0.0000}"),
            new($"[red]Longitude: [/]{coordinates.Longitude:0.0000}"),
            new($"[red]Country: [/]{Escape(location.Country)}"),
            new($"[red]State: [/]{Escape(location.State)}")
        }))
        {
            Header = new PanelHeader("Location"),
            Width = 120
        };
    }

    /// <summary>
    /// Builds a weather panel with escaped descriptions and explicit unavailable values.
    /// Optional numeric data is not displayed as a fabricated zero measurement.
    /// </summary>
    /// <param name="weather">The weather response with its main measurements.</param>
    /// <returns>A weather panel with UTC sunrise and sunset times when available.</returns>
    /// <exception cref="ArgumentException">The weather response has no main measurements.</exception>
    public static Panel CreateWeatherPanel(WeatherRoot weather)
    {
        Main main = weather.MainWeather
            ?? throw new ArgumentException("Main weather measurements are missing.", nameof(weather));
        List<Markup> rows =
        [
            new($"[red]Temperature: [/]{main.Temperature}\u00b0 C"),
            new($"[red]Feels Like: [/]{main.FeelsLikeTemperature}\u00b0 C"),
            new($"[red]Min Temperature: [/]{Escape(Measurement(main.MinTemperature, "\u00b0 C"))}"),
            new($"[red]Max Temperature: [/]{Escape(Measurement(main.MaxTemperature, "\u00b0 C"))}"),
            new("-----"),
            new($"[red]Pressure (Sea Level): [/]{main.Pressure} hPa"),
            new($"[red]Humidity: [/]{main.Humidity} %"),
            new($"[red]Sunrise (UTC): [/]{Escape(weather.System?.Sunrise?.ToString("g"))}"),
            new($"[red]Sunset (UTC): [/]{Escape(weather.System?.Sunset?.ToString("g"))}")
        ];

        if (weather.WeatherInfos is { Count: > 0 } conditions)
        {
            foreach (WeatherInfo condition in conditions)
            {
                rows.Add(new($"[red]Conditions: [/]{Escape(condition?.Description)}"));
            }
        }
        else
        {
            rows.Add(new($"[red]Conditions: [/]{Escape(null)}"));
        }

        return new Panel(new Rows(rows))
        {
            Header = new PanelHeader("Current Weather"),
            Width = 120
        };
    }

    private static string Escape(string? value) => Markup.Escape(value ?? "[not available]");

    private static string? Measurement(double? value, string unit)
        => value.HasValue ? $"{value.Value} {unit}" : null;
}
