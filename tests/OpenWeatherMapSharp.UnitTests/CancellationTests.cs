using System.Net;
using OpenWeatherMapSharp.Models.Enums;
using Xunit;

namespace OpenWeatherMapSharp.UnitTests;

/// <summary>
/// Exercises cancellation through the new interface rather than only concrete methods.
/// Tests cover every overload, in-flight cancellation, and subsequent reuse of the
/// same service so that cancellation remains scoped to an individual request.
/// </summary>
public class CancellationTests
{
    /// <summary>
    /// A canceled request must throw cancellation before the handler is invoked,
    /// including requests made through deprecated overloads.
    /// </summary>
    [Theory]
    [InlineData("weather")]
    [InlineData("weather-city")]
    [InlineData("weather-id")]
    [InlineData("forecast")]
    [InlineData("forecast-city")]
    [InlineData("forecast-id")]
    [InlineData("direct")]
    [InlineData("zip")]
    [InlineData("reverse")]
    [InlineData("air")]
    [InlineData("air-forecast")]
    [InlineData("air-history")]
    public async Task CanceledTokens_AreHonoredByEveryOverload(string operation)
    {
        using MockHttpMessageHandler handler = new("{}");
        using HttpClient client = new(handler);
        ICancellableOpenWeatherMapService service = new OpenWeatherMapService("test-key", client);
        using CancellationTokenSource source = new();
        source.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Request(service, operation, source.Token));

        Assert.Equal(0, handler.RequestCount);
    }

    /// <summary>
    /// Cancels an active HTTP request deterministically and verifies cancellation is
    /// propagated, not returned as an API failure or applied to later requests.
    /// </summary>
    [Fact]
    public async Task InFlightCancellation_PropagatesWithoutDisposingTheClient()
    {
        TaskCompletionSource entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        int calls = 0;
        using MockHttpMessageHandler handler = new(async (_, token) =>
        {
            if (Interlocked.Increment(ref calls) == 1)
            {
                entered.SetResult();
                await Task.Delay(Timeout.Infinite, token);
            }

            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") };
        });
        using HttpClient client = new(handler);
        using CancellationTokenSource source = new();
        ICancellableOpenWeatherMapService service = new OpenWeatherMapService("test-key", client);

        Task request = Request(service, "weather", source.Token);
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        source.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => request);

        IOpenWeatherMapService originalContract = service;
        Assert.True((await originalContract.GetWeatherAsync(48.89, 8.69)).IsSuccess);
        Assert.Equal(2, handler.RequestCount);
    }

    private static Task Request(ICancellableOpenWeatherMapService service, string operation, CancellationToken token)
    {
        DateTime start = new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
#pragma warning disable CS0618 // Exercise the new overloads for existing legacy endpoints as well.
        return operation switch
        {
            "weather" => service.GetWeatherAsync(48.89, 8.69, LanguageCode.EN, Unit.Standard, token),
            "weather-city" => service.GetWeatherAsync("City", LanguageCode.EN, Unit.Standard, token),
            "weather-id" => service.GetWeatherAsync(1, LanguageCode.EN, Unit.Standard, token),
            "forecast" => service.GetForecastAsync(48.89, 8.69, LanguageCode.EN, Unit.Standard, token),
            "forecast-city" => service.GetForecastAsync("City", LanguageCode.EN, Unit.Standard, token),
            "forecast-id" => service.GetForecastAsync(1, LanguageCode.EN, Unit.Standard, token),
            "direct" => service.GetLocationByNameAsync("City", 5, token),
            "zip" => service.GetLocationByZipAsync("75172,DE", token),
            "reverse" => service.GetLocationByLatLonAsync(48.89, 8.69, 5, token),
            "air" => service.GetAirPollutionAsync(48.89, 8.69, token),
            "air-forecast" => service.GetAirPollutionForecastAsync(48.89, 8.69, token),
            "air-history" => service.GetAirPollutionHistoryAsync(48.89, 8.69, start, start.AddDays(1), token),
            _ => throw new ArgumentOutOfRangeException(nameof(operation))
        };
#pragma warning restore CS0618
    }
}
