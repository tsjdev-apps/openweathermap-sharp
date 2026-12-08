using System.Globalization;
using System.Net;
using OpenWeatherMapSharp.Models;
using OpenWeatherMapSharp.Models.Enums;
using Xunit;

namespace OpenWeatherMapSharp.UnitTests;

/// <summary>
/// Exercises the real API client against an in-memory HTTP mock service.
/// Tests verify endpoint routing, query encoding, documented JSON contracts,
/// and failure handling without credentials, network access, or time-dependent data.
/// </summary>
public class OpenWeatherMapServiceTests
{
    private const string ApiKey = "test-key";

    private const string WeatherJson = """
        {
          "coord": { "lat": 48.89, "lon": 8.69 },
          "weather": [{ "id": 501, "main": "Rain", "description": "moderate rain", "icon": "10d" }],
          "base": "stations",
          "main": {
            "temp": 12.5, "feels_like": 11.2, "temp_min": 10.1, "temp_max": 14.3,
            "pressure": 1015, "humidity": 64, "sea_level": 1015, "grnd_level": 933
          },
          "visibility": 10000,
          "wind": { "speed": 3.2, "deg": 121, "gust": 5.4 },
          "rain": { "1h": 2.73 },
          "clouds": { "all": 83 },
          "dt": 1735689600,
          "sys": { "type": 2, "id": 123, "message": 0.01, "country": "DE", "sunrise": 1735714800, "sunset": 1735743600 },
          "timezone": 3600, "id": 2853969, "name": "Pforzheim", "cod": 200
        }
        """;

    private const string ForecastJson = """
        {
          "cod": "200", "message": 0, "cnt": 1,
          "list": [{
            "dt": 1735689600,
            "main": { "temp": 2.5, "temp_kf": 0.4, "sea_level": 1013, "grnd_level": 975 },
            "weather": [{ "id": 600, "main": "Snow", "description": "light snow", "icon": "13n" }],
            "clouds": { "all": 95 }, "wind": { "speed": 1.5, "deg": 45, "gust": 2.3 },
            "visibility": 8000, "pop": 0.8, "rain": { "3h": 1.25 }, "snow": { "3h": 2.5 },
            "sys": { "pod": "n" }, "dt_txt": "2025-01-01 00:00:00"
          }],
          "city": {
            "id": 2853969, "name": "Pforzheim", "coord": { "lat": 48.89, "lon": 8.69 },
            "country": "DE", "population": 125000, "timezone": 3600,
            "sunrise": 1735714800, "sunset": 1735743600
          }
        }
        """;

    private const string GeocodingJson = """
        [{
          "name": "Pforzheim", "local_names": { "de": "Pforzheim", "en": "Pforzheim" },
          "lat": 48.89, "lon": 8.69, "country": "DE", "state": "Baden-Wuerttemberg"
        }]
        """;

    private const string PollutionJson = """
        {
          "coord": { "lat": 48.89, "lon": 8.69 },
          "list": [{
            "main": { "aqi": 2 },
            "components": { "co": 270.3, "no": 5.8, "no2": 43.1, "o3": 4.7, "so2": 14.5, "pm2_5": 13.4, "pm10": 15.5, "nh3": 0.2 },
            "dt": 1735689600
          }]
        }
        """;

    /// <summary>
    /// Verifies the current-weather JSON contract, including hourly precipitation,
    /// measurement units, UTC timestamps, optional snow, and weather icon helpers.
    /// </summary>
    [Fact]
    public async Task GetWeather_DeserializesDocumentedResponse()
    {
        using MockHttpMessageHandler handler = new(WeatherJson);
        using HttpClient client = new(handler);
        OpenWeatherMapService service = new(ApiKey, client);

        OpenWeatherMapServiceResponse<WeatherRoot> result = await service.GetWeatherAsync(48.89, 8.69);

        Assert.True(result.IsSuccess, result.Error);
        Assert.Null(result.Error);
        WeatherRoot weather = Assert.IsType<WeatherRoot>(result.Response);
        Assert.NotNull(weather.Coordinates);
        Assert.NotNull(weather.MainWeather);
        Assert.NotNull(weather.Wind);
        Assert.NotNull(weather.Rain);
        Assert.NotNull(weather.System);
        Assert.Equal(48.89, weather.Coordinates.Latitude);
        Assert.Equal(8.69, weather.Coordinates.Longitude);
        Assert.Equal("Pforzheim", weather.Name);
        Assert.Equal(12.5, weather.MainWeather.Temperature);
        Assert.Equal(11.2, weather.MainWeather.FeelsLikeTemperature);
        Assert.Equal(933, weather.MainWeather.GroundLevelPressure);
        Assert.Equal(5.4, weather.Wind.Gust);
        Assert.Equal(2.73, weather.Rain.OneHour);
        Assert.Null(weather.Snow);
        Assert.Equal(3600, weather.Timezone);
        Assert.Equal("DE", weather.System.Country);
        Assert.Equal(0.01, weather.System.Message);
        Assert.Equal(new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), weather.Date);
        Assert.Equal(DateTimeKind.Utc, weather.System.Sunrise?.Kind);
        Assert.Equal("10d", weather.IconName);
        Assert.EndsWith("/10d.png", weather.Icon);
        Assert.EndsWith("/10d@2x.png", weather.Icon2x);
        Assert.EndsWith("/10d@4x.png", weather.Icon4x);
    }

    /// <summary>
    /// Ensures weather coordinates always use invariant decimal points, and that
    /// localization and measurement options use OpenWeather's actual query codes.
    /// </summary>
    [Theory]
    [InlineData(LanguageCode.EN, Unit.Standard, "en", "standard")]
    [InlineData(LanguageCode.DE, Unit.Metric, "de", "metric")]
    [InlineData(LanguageCode.PT_BR, Unit.Imperial, "pt_br", "imperial")]
    [InlineData(LanguageCode.ZH_CN, Unit.Metric, "zh_cn", "metric")]
    [InlineData(LanguageCode.ES, Unit.Standard, "es", "standard")]
    public async Task GetWeather_FormatsQueryIndependentlyOfCulture(
        LanguageCode language, Unit unit, string expectedLanguage, string expectedUnit)
    {
        CultureInfo originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
            using MockHttpMessageHandler handler = new(request =>
            {
                AssertRequest(request, "/data/2.5/weather",
                    $"lat=48.89&lon=8.69&units={expectedUnit}&lang={expectedLanguage}&appid={ApiKey}");
                return JsonResponse(WeatherJson);
            });
            using HttpClient client = new(handler);

            OpenWeatherMapServiceResponse<WeatherRoot> result = await new OpenWeatherMapService(ApiKey, client)
                .GetWeatherAsync(48.89, 8.69, language, unit);

            Assert.True(result.IsSuccess, result.Error);
            Assert.Equal(1, handler.RequestCount);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    /// <summary>
    /// Checks the five-day forecast schema, especially three-hour precipitation,
    /// per-entry day/night metadata, and the city's UTC offset.
    /// </summary>
    [Fact]
    public async Task GetForecast_DeserializesDocumentedResponse()
    {
        using MockHttpMessageHandler handler = new(request =>
        {
            AssertRequest(request, "/data/2.5/forecast",
                $"lat=48.89&lon=8.69&units=metric&lang=de&appid={ApiKey}");
            return JsonResponse(ForecastJson);
        });
        using HttpClient client = new(handler);

        OpenWeatherMapServiceResponse<ForecastRoot> result = await new OpenWeatherMapService(ApiKey, client)
            .GetForecastAsync(48.89, 8.69, LanguageCode.DE, Unit.Metric);

        Assert.True(result.IsSuccess, result.Error);
        Assert.Null(result.Error);
        ForecastRoot forecast = Assert.IsType<ForecastRoot>(result.Response);
        Assert.NotNull(forecast.City);
        Assert.NotNull(forecast.City.Coordinates);
        Assert.NotNull(forecast.Items);
        Assert.Equal("200", forecast.Code);
        Assert.Equal(1, forecast.Count);
        Assert.Equal(3600, forecast.City.Timezone);
        Assert.Equal(48.89, forecast.City.Coordinates.Latitude);
        ForecastItem entry = Assert.Single(forecast.Items);
        Assert.NotNull(entry.Rain);
        Assert.NotNull(entry.Snow);
        Assert.NotNull(entry.MainWeather);
        Assert.NotNull(entry.System);
        Assert.Equal(1.25, entry.Rain.ThreeHours);
        Assert.Equal(2.5, entry.Snow.ThreeHours);
        Assert.Equal(0.8, entry.Probability);
        Assert.Equal(0.4, entry.MainWeather.TemperatureCorrection);
        Assert.Equal("n", entry.System.PartOfDay);
        Assert.Equal("2025-01-01 00:00:00", entry.DateText);
        Assert.Equal(new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), entry.Date);
        Assert.Equal("13n", entry.IconName);
    }

    /// <summary>
    /// Keeps the deprecated city-name and city-ID overloads operational while
    /// ensuring city text cannot inject additional query parameters.
    /// </summary>
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task LegacyLookups_UseExpectedEndpointAndEncodedQuery(bool forecast, bool useId)
    {
        using MockHttpMessageHandler handler = new(request =>
        {
            string path = forecast ? "/data/2.5/forecast" : "/data/2.5/weather";
            string location = useId ? "id=2853969" : "q=Baden%20%26%20Baden%2CDE";
            AssertRequest(request, path, $"{location}&units=metric&lang=de&appid={ApiKey}");
            return JsonResponse(forecast ? ForecastJson : WeatherJson);
        });
        using HttpClient client = new(handler);
        OpenWeatherMapService service = new(ApiKey, client);

#pragma warning disable CS0618 // Deliberately test the preserved legacy overloads.
        if (forecast)
        {
            OpenWeatherMapServiceResponse<ForecastRoot> result = useId
                ? await service.GetForecastAsync(2853969, LanguageCode.DE, Unit.Metric)
                : await service.GetForecastAsync("Baden & Baden,DE", LanguageCode.DE, Unit.Metric);
            Assert.True(result.IsSuccess, result.Error);
            Assert.NotNull(result.Response);
            Assert.NotNull(result.Response.City);
            Assert.Equal("Pforzheim", result.Response.City.Name);
        }
        else
        {
            OpenWeatherMapServiceResponse<WeatherRoot> result = useId
                ? await service.GetWeatherAsync(2853969, LanguageCode.DE, Unit.Metric)
                : await service.GetWeatherAsync("Baden & Baden,DE", LanguageCode.DE, Unit.Metric);
            Assert.True(result.IsSuccess, result.Error);
            Assert.NotNull(result.Response);
            Assert.Equal("Pforzheim", result.Response.Name);
        }
#pragma warning restore CS0618
        Assert.Equal(1, handler.RequestCount);
    }

    /// <summary>
    /// Verifies direct geocoding encodes reserved and non-ASCII characters, honors
    /// the result limit, and maps localized names and optional state metadata.
    /// </summary>
    [Fact]
    public async Task GetLocationByName_EncodesSearchAndApiKey()
    {
        using MockHttpMessageHandler handler = new(request =>
        {
            AssertRequest(request, "/geo/1.0/direct",
                "q=M%C3%BCnchen%20%26%20Umgebung%2CDE&limit=3&appid=key%2B%26%23%3F");
            return JsonResponse(GeocodingJson);
        });
        using HttpClient client = new(handler);

        OpenWeatherMapServiceResponse<List<GeocodeInfo>> result = await new OpenWeatherMapService("key+&#?", client)
            .GetLocationByNameAsync("M\u00fcnchen & Umgebung,DE", 3);

        Assert.True(result.IsSuccess, result.Error);
        Assert.NotNull(result.Response);
        GeocodeInfo location = Assert.Single(result.Response);
        Assert.NotNull(location.LocalNames);
        Assert.Equal("Pforzheim", location.LocalNames["de"]);
        Assert.Equal("DE", location.Country);
        Assert.Equal("Baden-Wuerttemberg", location.State);
        Assert.Equal(48.89, location.Latitude);
        Assert.Equal(8.69, location.Longitude);
    }

    /// <summary>
    /// Confirms postal codes retain spaces and the country suffix as a single encoded
    /// parameter, and that the ZIP-specific JSON object is not treated as a result list.
    /// </summary>
    [Fact]
    public async Task GetLocationByZip_EncodesPostalCodeAndCountry()
    {
        using MockHttpMessageHandler handler = new(request =>
        {
            AssertRequest(request, "/geo/1.0/zip", $"zip=SW1A%201AA%2CGB&appid={ApiKey}");
            return JsonResponse("""
                { "zip": "SW1A 1AA", "name": "London", "lat": 51.5, "lon": -0.14, "country": "GB" }
                """);
        });
        using HttpClient client = new(handler);

        OpenWeatherMapServiceResponse<GeocodeZipInfo> result = await new OpenWeatherMapService(ApiKey, client).GetLocationByZipAsync("SW1A 1AA,GB");

        Assert.True(result.IsSuccess, result.Error);
        Assert.NotNull(result.Response);
        Assert.Equal("SW1A 1AA", result.Response.ZipCode);
        Assert.Equal("GB", result.Response.Country);
        Assert.Equal(-0.14, result.Response.Longitude);
    }

    /// <summary>
    /// Verifies reverse geocoding sends coordinates and a configurable result limit,
    /// and accepts responses without optional localized names or state information.
    /// </summary>
    [Fact]
    public async Task GetLocationByLatLon_UsesReverseGeocoding()
    {
        using MockHttpMessageHandler handler = new(request =>
        {
            AssertRequest(request, "/geo/1.0/reverse", $"lat=48.89&lon=8.69&limit=2&appid={ApiKey}");
            return JsonResponse("""[{"name":"Pforzheim","lat":48.89,"lon":8.69,"country":"DE"}]""");
        });
        using HttpClient client = new(handler);

        OpenWeatherMapServiceResponse<List<GeocodeInfo>> result = await new OpenWeatherMapService(ApiKey, client).GetLocationByLatLonAsync(48.89, 8.69, 2);

        Assert.True(result.IsSuccess, result.Error);
        Assert.NotNull(result.Response);
        GeocodeInfo location = Assert.Single(result.Response);
        Assert.Equal("Pforzheim", location.Name);
        Assert.Null(location.State);
        Assert.Null(location.LocalNames);
    }

    /// <summary>
    /// Distinguishes a successful geocoding lookup with no matches from an HTTP
    /// or deserialization failure and verifies the default five-result limit.
    /// </summary>
    [Fact]
    public async Task GetLocationByName_WithNoMatches_ReturnsSuccessfulEmptyList()
    {
        using MockHttpMessageHandler handler = new(request =>
        {
            AssertRequest(request, "/geo/1.0/direct", $"q=Unknown&limit=5&appid={ApiKey}");
            return JsonResponse("[]");
        });
        using HttpClient client = new(handler);

        OpenWeatherMapServiceResponse<List<GeocodeInfo>> result = await new OpenWeatherMapService(ApiKey, client).GetLocationByNameAsync("Unknown");

        Assert.True(result.IsSuccess, result.Error);
        Assert.Null(result.Error);
        Assert.NotNull(result.Response);
        Assert.Empty(result.Response);
    }

    /// <summary>
    /// Checks all air-pollution routes against fixed UTC dates and verifies AQI
    /// and every pollutant concentration without relying on today's real measurements.
    /// </summary>
    [Theory]
    [InlineData("current", "/data/2.5/air_pollution", "")]
    [InlineData("forecast", "/data/2.5/air_pollution/forecast", "")]
    [InlineData("history", "/data/2.5/air_pollution/history", "&start=1735689600&end=1735776000")]
    public async Task GetAirPollution_UsesDocumentedRoutesAndSchema(string operation, string path, string range)
    {
        using MockHttpMessageHandler handler = new(request =>
        {
            AssertRequest(request, path, $"lat=48.89&lon=8.69{range}&appid={ApiKey}");
            return JsonResponse(PollutionJson);
        });
        using HttpClient client = new(handler);
        OpenWeatherMapService service = new(ApiKey, client);
        DateTime start = new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        OpenWeatherMapServiceResponse<AirPollutionRoot> result = operation switch
        {
            "current" => await service.GetAirPollutionAsync(48.89, 8.69),
            "forecast" => await service.GetAirPollutionForecastAsync(48.89, 8.69),
            "history" => await service.GetAirPollutionHistoryAsync(48.89, 8.69, start, start.AddDays(1)),
            _ => throw new ArgumentOutOfRangeException(nameof(operation))
        };

        Assert.True(result.IsSuccess, result.Error);
        Assert.NotNull(result.Response);
        Assert.NotNull(result.Response.Coordinates);
        Assert.NotNull(result.Response.Entries);
        Assert.Equal(48.89, result.Response.Coordinates.Latitude);
        Assert.Equal(8.69, result.Response.Coordinates.Longitude);
        AirPollutionEntry entry = Assert.Single(result.Response.Entries);
        Assert.NotNull(entry.AQI);
        Assert.NotNull(entry.Components);
        Assert.Equal(start, entry.Date);
        Assert.Equal(2, entry.AQI.Index);
        Assert.Equal(270.3, entry.Components.CarbonMonoxide);
        Assert.Equal(5.8, entry.Components.NitrogenMonoxide);
        Assert.Equal(43.1, entry.Components.NitrogenDioxide);
        Assert.Equal(4.7, entry.Components.Ozone);
        Assert.Equal(14.5, entry.Components.SulfurDioxide);
        Assert.Equal(13.4, entry.Components.FineParticlesMatter);
        Assert.Equal(15.5, entry.Components.CoarseParticulateMatter);
        Assert.Equal(0.2, entry.Components.Ammonia);
    }

    /// <summary>
    /// Retains both the HTTP status and API error details for invalid coordinates,
    /// authentication errors, quota exhaustion, and upstream service failures.
    /// </summary>
    [Theory]
    [InlineData(HttpStatusCode.BadRequest, "wrong latitude")]
    [InlineData(HttpStatusCode.Unauthorized, "Invalid API key")]
    [InlineData(HttpStatusCode.TooManyRequests, "quota exceeded")]
    [InlineData(HttpStatusCode.InternalServerError, "upstream failure")]
    public async Task HttpErrors_ReturnFailureWithStatusAndResponseBody(HttpStatusCode status, string message)
    {
        using MockHttpMessageHandler handler = new($$"""{"cod":{{(int)status}},"message":"{{message}}"}""", status);
        using HttpClient client = new(handler);

        OpenWeatherMapServiceResponse<WeatherRoot> result = await new OpenWeatherMapService(ApiKey, client).GetWeatherAsync(48.89, 8.69);

        Assert.False(result.IsSuccess);
        Assert.Null(result.Response);
        Assert.Contains(((int)status).ToString(CultureInfo.InvariantCulture), result.Error);
        Assert.Contains(message, result.Error);
    }

    /// <summary>
    /// Ensures empty, null, malformed, and incompatible JSON bodies never become
    /// success-shaped responses with no usable data.
    /// </summary>
    [Theory]
    [InlineData("", "Empty response")]
    [InlineData("   ", "Empty response")]
    [InlineData("null", "JSON null")]
    [InlineData("{broken", "Invalid JSON")]
    [InlineData("[]", "Invalid JSON")]
    public async Task InvalidBodies_ReturnExplicitFailure(string json, string expectedError)
    {
        using MockHttpMessageHandler handler = new(json);
        using HttpClient client = new(handler);

        OpenWeatherMapServiceResponse<WeatherRoot> result = await new OpenWeatherMapService(ApiKey, client).GetWeatherAsync(48.89, 8.69);

        Assert.False(result.IsSuccess);
        Assert.Null(result.Response);
        Assert.Contains(expectedError, result.Error);
    }

    /// <summary>
    /// Converts expected transport errors into explicit service failures without
    /// exposing potentially credential-bearing request URLs from exception messages.
    /// </summary>
    [Theory]
    [InlineData(false, "HTTP request failed")]
    [InlineData(true, "timed out or was canceled")]
    public async Task TransportFailures_ReturnExplicitFailure(bool timeout, string expectedError)
    {
        using MockHttpMessageHandler handler = new(_ =>
        {
            if (timeout)
            {
                throw new TaskCanceledException("request canceled");
            }

            throw new HttpRequestException("https://example.invalid/?appid=private-key");
        });
        using HttpClient client = new(handler);

        OpenWeatherMapServiceResponse<WeatherRoot> result = await new OpenWeatherMapService(ApiKey, client).GetWeatherAsync(48.89, 8.69);

        Assert.False(result.IsSuccess);
        Assert.Null(result.Response);
        Assert.Contains(expectedError, result.Error);
        Assert.DoesNotContain("private-key", result.Error);
    }

    /// <summary>
    /// Ensures programming errors in a custom handler are propagated rather than
    /// hidden by a broad exception handler and disguised as ordinary API failures.
    /// </summary>
    [Fact]
    public async Task UnexpectedHandlerErrors_AreNotSwallowed()
    {
        using MockHttpMessageHandler handler = new(_ => throw new InvalidOperationException("handler bug"));
        using HttpClient client = new(handler);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => new OpenWeatherMapService(ApiKey, client).GetWeatherAsync(48.89, 8.69));
    }

    /// <summary>
    /// Verifies response resources are released while the injected HTTP client
    /// stays alive and can process another request after the first one completes.
    /// </summary>
    [Fact]
    public async Task Requests_DisposeResponsesButKeepCallerOwnedClientUsable()
    {
        List<HttpResponseMessage> responses = [];
        using MockHttpMessageHandler handler = new(_ =>
        {
            HttpResponseMessage response = JsonResponse(WeatherJson);
            responses.Add(response);
            return response;
        });
        using HttpClient client = new(handler);
        OpenWeatherMapService service = new(ApiKey, client);

        Assert.True((await service.GetWeatherAsync(48.89, 8.69)).IsSuccess);
        Assert.True((await service.GetWeatherAsync(48.89, 8.69)).IsSuccess);

        Assert.Equal(2, handler.RequestCount);
        foreach (HttpResponseMessage response in responses)
        {
            await Assert.ThrowsAsync<ObjectDisposedException>(() => response.Content.ReadAsStringAsync());
        }
    }

    private static HttpResponseMessage JsonResponse(string json)
        => new(HttpStatusCode.OK) { Content = new StringContent(json) };

    private static void AssertRequest(HttpRequestMessage request, string path, string query)
    {
        Assert.Equal(HttpMethod.Get, request.Method);
        Uri uri = Assert.IsType<Uri>(request.RequestUri);
        Assert.Equal("https", uri.Scheme);
        Assert.Equal("api.openweathermap.org", uri.Host);
        Assert.Equal(path, uri.AbsolutePath);
        Assert.Equal(query, uri.GetComponents(UriComponents.Query, UriFormat.UriEscaped));
        Assert.Empty(uri.Fragment);
    }
}
