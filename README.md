# OpenWeatherMapSharp

A .NET client wrapper for [https://openweathermap.org](https://openweathermap.org) written in .NET Standard 2.0

## Installation

Install the package via [NuGet](https://www.nuget.org/packages/OpenWeatherMapSharp).

[![Nuget](https://img.shields.io/nuget/v/OpenWeatherMapSharp)](https://www.nuget.org/packages/OpenWeatherMapSharp)

## Supported free APIs

The implementation was checked against the official OpenWeather documentation on December 8, 2026:

| API | Endpoint | Documentation |
| --- | --- | --- |
| Current weather | `/data/2.5/weather` | [Current Weather](https://openweathermap.org/current) |
| Five-day forecast, three-hour intervals | `/data/2.5/forecast` | [5 day / 3 hour Forecast](https://openweathermap.org/forecast5) |
| Direct, reverse, and ZIP geocoding | `/geo/1.0/direct`, `/reverse`, `/zip` | [Geocoding](https://openweathermap.org/api/geocoding-api) |
| Current, four-day hourly forecast, and historical air pollution | `/data/2.5/air_pollution`, `/forecast`, `/history` | [Air Pollution](https://openweathermap.org/api/air-pollution) |

These APIs are included in the [free plan](https://openweathermap.org/price), currently limited to
60 calls/minute and 1,000,000 calls/month. An activated API key is still required for real requests.
One Call requires a separate subscription and is not used by this library.

Use geocoding followed by coordinate-based weather requests. Direct geocoding accepts city names
with optional state/country suffixes and returns up to five results. ZIP lookup accepts a postal
code and country, for example `"75172,DE"`. Air pollution history starts on November 27, 2020;
pass UTC dates. Returned Unix timestamps are UTC; timezone offsets are in seconds.
Current precipitation uses `Volume.OneHour`; forecast precipitation uses `Volume.ThreeHours`.
Optional weather phenomena and geocoding metadata can be absent, so check for null before use.

## Migrating to 5.0.0

Version 5 intentionally changes the model and validation contracts. Recompile consumers and
handle nullable results and optional fields instead of assuming they are always present:

- Response data, errors, nested objects, strings, and collections have nullable annotations.
  `IsSuccess` alone does not prove that every nested API field exists.
- Optional visibility, minimum/maximum temperatures, sea/ground-level pressure, forecast
  temperature correction, gusts, and legacy system metadata now use nullable value types.
  Missing sunrise/sunset timestamps and their computed UTC dates are also null, not the Unix epoch.
  These property-type changes are binary breaking; rebuild dependent assemblies.
- `IconName`, `Icon`, `Icon2x`, and `Icon4x` return null for missing or empty weather lists
  or missing/blank icon codes instead of throwing or building invalid URLs.
- Null text throws `ArgumentNullException`; blank keys, cities, postal codes, and geocoding
  queries throw `ArgumentException`. Coordinates must be finite and within latitude [-90, 90]
  and longitude [-180, 180]. City IDs must be positive, geocoding limits must be 1–5,
  and language/unit values must be defined enum members.
- Historical ranges require `DateTimeKind.Utc`, a start on or after November 27, 2020,
  and an end strictly after the start. Invalid ranges and numeric arguments throw argument
  exceptions locally, before HTTP, instead of returning failed API responses.

The original service methods and `IOpenWeatherMapService` members remain unchanged.
Cancellation is additive through new overloads and `ICancellableOpenWeatherMapService`;
existing interface implementations do not need new members.

## Development

Install the .NET 11 SDK selected by [global.json](./global.json). The library continues to target
.NET Standard 2.0; the console sample and tests target .NET 11.
Open [OpenWeatherMapSharp.slnx](./OpenWeatherMapSharp.slnx), organized into `src/`, `tests/`, and `samples/`
solution folders. Shared build defaults live in [Directory.Build.props](./Directory.Build.props);
stable NuGet versions are managed centrally in [Directory.Packages.props](./Directory.Packages.props).
[NuGet.Config](./NuGet.Config) clears inherited package sources and uses only the official
NuGet.org v3 feed. It is discovered automatically for local and CI restores.
[.editorconfig](./.editorconfig) defines formatting conventions.

```shell
dotnet restore OpenWeatherMapSharp.slnx
dotnet build OpenWeatherMapSharp.slnx --configuration Release --no-restore
dotnet test OpenWeatherMapSharp.slnx --configuration Release --no-build --no-restore --collect:"XPlat Code Coverage" --results-directory artifacts/test-results --logger "trx;LogFileName=tests.trx"
```

Unit tests run the real client against an in-memory mock HTTP service. They never call OpenWeather
and require neither an API key nor secrets in CI. CI uses the same SDK and commands.
The workflow publishes TRX results and Cobertura coverage from `artifacts/test-results/`
as the `test-results-and-coverage` artifact, including on test failure, with 14-day retention.
Keep one class per file and document types and public members with English XML comments.
Library builds generate XML documentation and reject missing or malformed public documentation.

## Usage

First you need to get a free API key from [openweathermap.org](https://www.openweathermap.org). You can create a new account and you will find your API keys [here](https://home.openweathermap.org/api_keys).

You need to create a new instance of `OpenWeatherMapService` passing in the *API key*. There is also an interface available, if you are using Dependency Injection.

The original `OpenWeatherMapService(string apiKey)` constructor reuses a shared HTTP client.
For dependency injection, custom HTTP policies, or mock testing, pass your own client:

```csharp
using HttpClient httpClient = new HttpClient();
IOpenWeatherMapService service = new OpenWeatherMapService(apiKey, httpClient);
OpenWeatherMapServiceResponse<WeatherRoot> result =
    await service.GetWeatherAsync(48.89, 8.69, unit: Unit.Metric);
```

The caller owns an injected `HttpClient`; the service does not dispose it. Reuse it for the lifetime
recommended by your application's HTTP client configuration. Expected HTTP, timeout, empty-body,
and JSON failures set `IsSuccess` to false and populate `Error`; HTTP errors retain the status and
response body. Unexpected programming/configuration exceptions propagate instead of being hidden.
Do not expose raw API error bodies to untrusted users.

For per-request cancellation, use the additional interface or the concrete service overloads.
All arguments before the token are explicit on the new overloads:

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

Pass your application's `CancellationToken` as `cancellationToken`. Caller cancellation
propagates as `OperationCanceledException`, rather than setting `IsSuccess = false`.
HTTP timeouts without caller cancellation remain failed responses. Cancellation does not
dispose the client or cancel other requests.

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

***HINT:*** City-name and city-ID weather/forecast overloads remain available for compatibility,
but OpenWeather has deprecated its built-in geocoder and no longer maintains it. Prefer the
Geocoding API followed by requests with *latitude* and *longitude*.

## Sample

The console sample first reads the `OPENWEATHERMAPAPIKEY` environment variable.
If it is missing, empty, or contains only whitespace, the sample prompts for the API key
with masked input and rejects blank entries. No API key needs to be stored in source code.
Panel values are escaped before rendering, so brackets in API text and the literal
`[not available]` placeholder are safe. Missing optional measurements are displayed explicitly.

Run the sample with:

```shell
dotnet run --project samples/OpenWeatherMapSharp.Console
```

Here is a screenshot of the `Console Application` using the [NuGet package](https://www.nuget.org/packages/OpenWeatherMapSharp) to get the current weather for a provided city.

![Console Application](./docs/openweathermapsharp-sample.png)

## Buy Me A Coffee

I appreciate any form of support to keep my *Open Source* activities going.

Whatever you decide, be it reading and sharing my blog posts, using my NuGet packages or buying me a coffee/book, thank you ❤️.

[![Buy Me A Coffee](https://cdn.buymeacoffee.com/buttons/default-yellow.png)](https://www.buymeacoffee.com/tsjdevapps)

## Contributing

Pull requests are welcome. For major changes, please open an issue first
to discuss what you would like to change.

Please make sure to update tests as appropriate.

## License

[MIT](https://choosealicense.com/licenses/mit/)
