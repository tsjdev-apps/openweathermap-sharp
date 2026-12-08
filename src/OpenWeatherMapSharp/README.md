# OpenWeatherMapSharp

A .NET client wrapper for [https://openweathermap.org](https://openweathermap.org) written in .NET Standard 2.0

## Installation

Install the package via [NuGet](https://www.nuget.org/packages/OpenWeatherMapSharp).

[![Nuget](https://img.shields.io/nuget/v/OpenWeatherMapSharp)](https://www.nuget.org/packages/OpenWeatherMapSharp)

## API compatibility

Checked against official OpenWeather documentation on December 8, 2026:

- [Current Weather](https://openweathermap.org/current): `/data/2.5/weather`.
- [5 day / 3 hour Forecast](https://openweathermap.org/forecast5): `/data/2.5/forecast`.
- [Geocoding](https://openweathermap.org/api/geocoding-api): `/geo/1.0/direct`, `/reverse`, and `/zip`.
- [Air Pollution](https://openweathermap.org/api/air-pollution): current, four-day hourly forecast,
  and history from November 27, 2020.

These endpoints belong to the [free plan](https://openweathermap.org/price), which still requires
an activated API key. The separately subscribed One Call API is not used.
Geocoding accepts up to five results; ZIP queries should include the country, e.g. `"75172,DE"`.
Pass UTC history dates. Response timestamps are UTC and location timezone offsets are in seconds.
`Volume.OneHour` maps current precipitation and `Volume.ThreeHours` maps forecast precipitation.
Optional measurements, localized names, and state information may be absent.

## Migrating to 5.0.0

Version 5 intentionally introduces nullable output contracts and strict local input validation.
Recompile dependent assemblies: optional numeric property types have changed, not just annotations.
Check nullable response data, nested objects, strings, and collections before accessing them.
Optional visibility, temperature extrema, sea/ground-level pressure, forecast temperature
correction, wind gusts, and legacy system metadata are nullable. Missing sunrise/sunset
timestamps and computed UTC dates are null instead of the Unix epoch.
Icon properties return null for missing/empty conditions or missing/blank icon codes.

Validation runs before HTTP: null text throws `ArgumentNullException`, blank text throws
`ArgumentException`, and invalid numeric arguments throw `ArgumentOutOfRangeException`.
API keys, cities, postal codes, and geocoding queries must not be blank. Coordinates must be
finite and within latitude [-90, 90] and longitude [-180, 180]; IDs must be positive;
geocoding limits must be 1–5 and language/unit enum values must be defined.
History dates must explicitly use `DateTimeKind.Utc`, start on or after November 27, 2020,
and end strictly after the start. Invalid date kinds throw `ArgumentException`.

The original method signatures and `IOpenWeatherMapService` members remain available.
Cancellation uses additional overloads and a derived interface, leaving existing interface
implementations unaffected. This does not undo the intentional breaking model changes.

## Usage

First you need to get a free API key from [openweathermap.org](https://www.openweathermap.org). You can create a new account and you will find your API keys on [your API keys page](https://home.openweathermap.org/api_keys).

You need to create a new instance of `OpenWeatherMapService` passing in the *API key*. There is also an interface available, if you are using Dependency Injection.

The one-argument constructor reuses a shared HTTP client. An additional constructor accepts a
caller-owned `HttpClient` for dependency injection, custom HTTP handlers, and network-free tests:

```csharp
using HttpClient httpClient = new HttpClient();
IOpenWeatherMapService service = new OpenWeatherMapService(apiKey, httpClient);
OpenWeatherMapServiceResponse<WeatherRoot> result =
    await service.GetWeatherAsync(48.89, 8.69, unit: Unit.Metric);
```

The service never disposes an injected client. Expected HTTP, timeout, empty-body, and JSON errors
return `IsSuccess = false` with an `Error`; HTTP failures include status and response body.
Unexpected programming/configuration exceptions propagate. Treat raw API error bodies as untrusted data.
The repository's unit tests use an in-memory mock HTTP service and need no API key or network.

Use `ICancellableOpenWeatherMapService` or the concrete service's additional overloads for
per-request cancellation. Their arguments, including the final token, are required:

```csharp
using HttpClient httpClient = new HttpClient();
ICancellableOpenWeatherMapService service = new OpenWeatherMapService(apiKey, httpClient);
OpenWeatherMapServiceResponse<WeatherRoot> result = await service.GetWeatherAsync(
    48.89, 8.69, LanguageCode.EN, Unit.Metric, cancellationToken);

if (result.IsSuccess && result.Response?.MainWeather is { } measurements)
{
    Console.WriteLine(measurements.Temperature);
}
```

Pass your application's `CancellationToken` as `cancellationToken`. Caller cancellation throws
`OperationCanceledException` rather than returning an API failure. HTTP timeouts without caller
cancellation remain failed responses. Canceling a request does not dispose the HTTP client
or cancel subsequent requests.

```csharp
/// <summary>
/// Gets forecast data for a location based 
/// on its geographic coordinates.
/// </summary>
Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
    double latitude,
    double longitude,
    LanguageCode language = LanguageCode.EN,
    Unit unit = Unit.Standard);

/// <summary>
/// Gets forecast data based on a city ID.
/// </summary>
[Obsolete]
Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
    int cityId,
    LanguageCode language = LanguageCode.EN,
    Unit unit = Unit.Standard);

/// <summary>
/// Gets forecast data based on a city name.
/// </summary>
[Obsolete]
Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
    string city,
    LanguageCode language = LanguageCode.EN,
    Unit unit = Unit.Standard);

/// <summary>
/// Gets current weather data for a location based on its geographic coordinates.
/// </summary>
Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
    double latitude,
    double longitude,
    LanguageCode language = LanguageCode.EN,
    Unit unit = Unit.Standard);

/// <summary>
/// Gets current weather data based on a city ID.
/// </summary>
[Obsolete]
Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
    int cityId,
    LanguageCode language = LanguageCode.EN,
    Unit unit = Unit.Standard);

/// <summary>
/// Gets current weather data based on a city name.
/// </summary>
[Obsolete]
Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
    string city,
    LanguageCode language = LanguageCode.EN,
    Unit unit = Unit.Standard);

/// <summary>
/// Gets a list of matching locations for a given query string.
/// </summary>
Task<OpenWeatherMapServiceResponse<List<GeocodeInfo>>> GetLocationByNameAsync(
    string query,
    int limit = 5);

/// <summary>
/// Gets geolocation information based on a ZIP or postal code.
/// </summary>
Task<OpenWeatherMapServiceResponse<GeocodeZipInfo>> GetLocationByZipAsync(
    string zipCode);

/// <summary>
/// Gets a list of matching locations for a given pair of coordinates.
/// </summary>
Task<OpenWeatherMapServiceResponse<List<GeocodeInfo>>> GetLocationByLatLonAsync(
    double latitude,
    double longitude,
    int limit = 5);

/// <summary>
/// Retrieves current air pollution data for a specific location.
/// </summary>
Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionAsync(
    double latitude,
    double longitude);

/// <summary>
/// Retrieves forecasted air pollution data for the coming days for a specific location.
/// </summary>
Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionForecastAsync(
    double latitude,
    double longitude);

/// <summary>
/// Retrieves historical air pollution data for a specific location and time range.
/// </summary>
Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionHistoryAsync(
    double latitude,
    double longitude,
    DateTime start,
    DateTime end);
```

***HINT:*** The obsolete city-name and city-ID weather/forecast overloads are preserved for
compatibility. OpenWeather no longer maintains its built-in geocoder; use the Geocoding API
followed by coordinate-based weather requests instead.

## License

[MIT](https://choosealicense.com/licenses/mit/)
