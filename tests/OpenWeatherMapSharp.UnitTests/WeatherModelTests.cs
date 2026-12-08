using System.Text.Json;
using OpenWeatherMapSharp.Models;
using Xunit;

namespace OpenWeatherMapSharp.UnitTests;

/// <summary>
/// Verifies model behavior for incomplete but valid JSON responses.
/// Missing weather conditions must not crash icon access, and absent optional
/// measurements must remain distinguishable from explicitly reported zero values.
/// </summary>
public class WeatherModelTests
{
    /// <summary>
    /// Covers missing, empty, null, and incomplete condition lists for both model types.
    /// </summary>
    [Theory]
    [InlineData("{}")]
    [InlineData("""{"weather":[]}""")]
    [InlineData("""{"weather":null}""")]
    [InlineData("""{"weather":[null]}""")]
    [InlineData("""{"weather":[{}]}""")]
    [InlineData("""{"weather":[{"icon":" "}]}""")]
    public void MissingIcons_ReturnNullInsteadOfThrowingOrCreatingInvalidUrls(string json)
    {
        WeatherRoot weather = Assert.IsType<WeatherRoot>(JsonSerializer.Deserialize<WeatherRoot>(json));
        ForecastItem forecast = Assert.IsType<ForecastItem>(JsonSerializer.Deserialize<ForecastItem>(json));

        Assert.Null(weather.IconName);
        Assert.Null(weather.Icon);
        Assert.Null(weather.Icon2x);
        Assert.Null(weather.Icon4x);
        Assert.Null(forecast.IconName);
        Assert.Null(forecast.Icon);
        Assert.Null(forecast.Icon2x);
        Assert.Null(forecast.Icon4x);
    }

    /// <summary>
    /// Demonstrates that omitted extrema, pressure, gusts, and sunrise values are null,
    /// while actual zero measurements and Unix epoch timestamps remain valid values.
    /// </summary>
    [Fact]
    public void OptionalMeasurements_DistinguishMissingValuesFromZero()
    {
        WeatherRoot missing = Assert.IsType<WeatherRoot>(JsonSerializer.Deserialize<WeatherRoot>(
            """{"main":{},"wind":{},"sys":{}}"""));
        WeatherRoot reported = Assert.IsType<WeatherRoot>(JsonSerializer.Deserialize<WeatherRoot>(
            """{"main":{"temp_min":0,"sea_level":0},"wind":{"gust":0},"sys":{"sunrise":0}}"""));

        Assert.Null(Assert.IsType<Main>(missing.MainWeather).MinTemperature);
        Assert.Null(Assert.IsType<Main>(missing.MainWeather).SeaLevelPressure);
        Assert.Null(Assert.IsType<Wind>(missing.Wind).Gust);
        Assert.Null(missing.System?.Sunrise);
        Assert.Equal(0, Assert.IsType<Main>(reported.MainWeather).MinTemperature);
        Assert.Equal(0, Assert.IsType<Main>(reported.MainWeather).SeaLevelPressure);
        Assert.Equal(0, Assert.IsType<Wind>(reported.Wind).Gust);
        Assert.Equal(DateTime.UnixEpoch, reported.System?.Sunrise);
    }
}
