using OpenWeatherMapSharp.ConsoleSample;
using OpenWeatherMapSharp.Models;
using Spectre.Console;
using Spectre.Console.Rendering;
using Xunit;

namespace OpenWeatherMapSharp.UnitTests;

/// <summary>
/// Renders the console sample's real panels into an in-memory text writer.
/// These regressions exercise Spectre's markup parser without a terminal, API key,
/// or network request, including missing state data and bracketed API text.
/// </summary>
public class SampleDisplayTests
{
    /// <summary>
    /// Ensures a missing state and markup-like API values are displayed literally
    /// rather than being interpreted as Spectre styles or causing parser exceptions.
    /// </summary>
    [Theory]
    [InlineData(null, "[not available]")]
    [InlineData("[unknown-style]State[/]", "[unknown-style]State[/]")]
    public void LocationPanel_EscapesApiValuesAndMissingState(string? state, string expectedState)
    {
        WeatherRoot weather = new() { Name = "[red]City[/]", Coordinates = new Coordinates() };
        GeocodeInfo location = new() { Country = "D[E]", State = state };

        string output = Render(SampleDisplay.CreateLocationPanel(weather, location));

        Assert.Contains("City: [red]City[/]", output);
        Assert.Contains("Country: D[E]", output);
        Assert.Contains($"State: {expectedState}", output);
    }

    /// <summary>
    /// Checks that descriptions are escaped and omitted optional values are explicitly
    /// marked unavailable rather than shown as fabricated temperature or sunrise data.
    /// </summary>
    [Fact]
    public void WeatherPanel_EscapesDescriptionsAndHandlesMissingMeasurements()
    {
        WeatherRoot weather = new()
        {
            MainWeather = new Main(),
            WeatherInfos = [new WeatherInfo { Description = "[unknown-style]rain[/]" }]
        };

        string output = Render(SampleDisplay.CreateWeatherPanel(weather));

        Assert.Contains("Conditions: [unknown-style]rain[/]", output);
        Assert.Contains("Min Temperature: [not available]", output);
        Assert.Contains("Sunrise (UTC): [not available]", output);
        Assert.Contains("Sunset (UTC): [not available]", output);
    }

    private static string Render(IRenderable panel)
    {
        using StringWriter writer = new();
        IAnsiConsole console = AnsiConsole.Create(new AnsiConsoleSettings
        {
            Out = new AnsiConsoleOutput(writer),
            Ansi = AnsiSupport.No,
            ColorSystem = ColorSystemSupport.NoColors
        });
        console.Profile.Width = 140;
        console.Write(panel);
        return writer.ToString();
    }
}
