using OpenWeatherMapSharp.Models;
using OpenWeatherMapSharp.Models.Enums;
using Xunit;

namespace OpenWeatherMapSharp.UnitTests;

/// <summary>
/// Verifies version 5's local argument validation and the exact documented boundaries.
/// Invalid input must identify its parameter and must never reach the mock HTTP service.
/// All history ranges are fixed to keep these tests independent of clock and time zone.
/// </summary>
public class RequestValidationTests
{
    /// <summary>
    /// Applies coordinate validation to every coordinate-based route, including NaN
    /// and infinity, which ordinary range comparisons alone would not reject reliably.
    /// </summary>
    [Theory]
    [InlineData(90.01, 0, "latitude")]
    [InlineData(-90.01, 0, "latitude")]
    [InlineData(double.NaN, 0, "latitude")]
    [InlineData(double.PositiveInfinity, 0, "latitude")]
    [InlineData(0, -180.01, "longitude")]
    [InlineData(0, 180.01, "longitude")]
    [InlineData(0, double.NaN, "longitude")]
    [InlineData(0, double.NegativeInfinity, "longitude")]
    public async Task InvalidCoordinates_AreRejectedByEveryCoordinateRoute(double latitude, double longitude, string parameter)
    {
        using MockHttpMessageHandler handler = new("{}");
        using HttpClient client = new(handler);
        OpenWeatherMapService service = new("test-key", client);
        DateTime start = new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        Func<Task>[] requests =
        [
            () => service.GetWeatherAsync(latitude, longitude),
            () => service.GetForecastAsync(latitude, longitude),
            () => service.GetLocationByLatLonAsync(latitude, longitude),
            () => service.GetAirPollutionAsync(latitude, longitude),
            () => service.GetAirPollutionForecastAsync(latitude, longitude),
            () => service.GetAirPollutionHistoryAsync(latitude, longitude, start, start.AddDays(1))
        ];

        foreach (Func<Task> request in requests)
        {
            Assert.Equal(parameter, (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(request)).ParamName);
        }
        Assert.Equal(0, handler.RequestCount);
    }

    /// <summary>
    /// Keeps the inclusive poles and antimeridian valid instead of accidentally rejecting
    /// coordinates at the API's documented limits.
    /// </summary>
    [Theory]
    [InlineData(-90, -180)]
    [InlineData(90, 180)]
    public async Task BoundaryCoordinates_AreAccepted(double latitude, double longitude)
    {
        using MockHttpMessageHandler handler = new("{}");
        using HttpClient client = new(handler);
        OpenWeatherMapServiceResponse<WeatherRoot> result = await new OpenWeatherMapService("test-key", client).GetWeatherAsync(latitude, longitude);
        Assert.True(result.IsSuccess, result.Error);
        Assert.Equal(1, handler.RequestCount);
    }

    /// <summary>
    /// Rejects missing credentials and blank request text without sending credentials
    /// to the network or silently converting null input into an empty query parameter.
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task MissingText_IsRejectedBeforeHttp(string? text)
    {
        using MockHttpMessageHandler handler = new("{}");
        using HttpClient client = new(handler);
        Assert.Equal("apiKey", Assert.ThrowsAny<ArgumentException>(() => new OpenWeatherMapService(text!, client)).ParamName);
        OpenWeatherMapService service = new("test-key", client);
        Assert.Equal("query", (await Assert.ThrowsAnyAsync<ArgumentException>(() => service.GetLocationByNameAsync(text!))).ParamName);
        Assert.Equal("zipCode", (await Assert.ThrowsAnyAsync<ArgumentException>(() => service.GetLocationByZipAsync(text!))).ParamName);
#pragma warning disable CS0618 // Validation also applies to the preserved legacy methods.
        Assert.Equal("city", (await Assert.ThrowsAnyAsync<ArgumentException>(() => service.GetWeatherAsync(text!))).ParamName);
        Assert.Equal("city", (await Assert.ThrowsAnyAsync<ArgumentException>(() => service.GetForecastAsync(text!))).ParamName);
#pragma warning restore CS0618
        Assert.Equal(0, handler.RequestCount);
    }

    /// <summary>
    /// Enforces both ends of the geocoding result limit on direct and reverse lookup.
    /// </summary>
    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task InvalidLimits_AreRejected(int limit)
    {
        using MockHttpMessageHandler handler = new("[]");
        using HttpClient client = new(handler);
        OpenWeatherMapService service = new("test-key", client);
        Assert.Equal("limit", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetLocationByNameAsync("City", limit))).ParamName);
        Assert.Equal("limit", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetLocationByLatLonAsync(0, 0, limit))).ParamName);
        Assert.Equal(0, handler.RequestCount);
    }

    /// <summary>
    /// Keeps one-result and five-result geocoding requests valid.
    /// </summary>
    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public async Task BoundaryLimits_AreAccepted(int limit)
    {
        using MockHttpMessageHandler handler = new("[]");
        using HttpClient client = new(handler);
        OpenWeatherMapServiceResponse<List<GeocodeInfo>> result = await new OpenWeatherMapService("test-key", client).GetLocationByNameAsync("City", limit);
        Assert.True(result.IsSuccess, result.Error);
    }

    /// <summary>
    /// Prevents undefined enum values and nonpositive legacy city IDs from becoming
    /// invalid API parameters, while retaining the original public parameter names.
    /// </summary>
    [Fact]
    public async Task InvalidOptionsAndCityIds_AreRejected()
    {
        using MockHttpMessageHandler handler = new("{}");
        using HttpClient client = new(handler);
        OpenWeatherMapService service = new("test-key", client);
        Assert.Equal("language", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetWeatherAsync(0d, 0d, (LanguageCode)999))).ParamName);
        Assert.Equal("unit", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetForecastAsync(0d, 0d, unit: (Unit)999))).ParamName);
#pragma warning disable CS0618 // Preserve and test named-argument compatibility of legacy overloads.
        Assert.Equal("cityId", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetWeatherAsync(cityId: 0))).ParamName);
        Assert.Equal("id", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetForecastAsync(id: -1))).ParamName);
#pragma warning restore CS0618
        Assert.Equal(0, handler.RequestCount);
    }

    /// <summary>
    /// Validates UTC kinds, the historical-data availability boundary, and ordered ranges.
    /// </summary>
    [Fact]
    public async Task History_RequiresExplicitUtcAndAnAvailableIncreasingRange()
    {
        using MockHttpMessageHandler handler = new("{}");
        using HttpClient client = new(handler);
        OpenWeatherMapService service = new("test-key", client);
        DateTime earliest = new(2020, 11, 27, 0, 0, 0, DateTimeKind.Utc);
        Assert.Equal("start", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetAirPollutionHistoryAsync(0, 0, earliest.AddSeconds(-1), earliest))).ParamName);
        Assert.Equal("start", (await Assert.ThrowsAsync<ArgumentException>(() => service.GetAirPollutionHistoryAsync(0, 0, DateTime.SpecifyKind(earliest, DateTimeKind.Unspecified), earliest.AddDays(1)))).ParamName);
        Assert.Equal("end", (await Assert.ThrowsAsync<ArgumentException>(() => service.GetAirPollutionHistoryAsync(0, 0, earliest, DateTime.SpecifyKind(earliest.AddDays(1), DateTimeKind.Local)))).ParamName);
        Assert.Equal("end", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetAirPollutionHistoryAsync(0, 0, earliest, earliest))).ParamName);
        Assert.Equal("end", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetAirPollutionHistoryAsync(0, 0, earliest.AddDays(1), earliest))).ParamName);
        Assert.Equal(0, handler.RequestCount);

        OpenWeatherMapServiceResponse<AirPollutionRoot> result = await service.GetAirPollutionHistoryAsync(0, 0, earliest, earliest.AddSeconds(1));
        Assert.True(result.IsSuccess, result.Error);
        Assert.Equal(1, handler.RequestCount);
    }
}
