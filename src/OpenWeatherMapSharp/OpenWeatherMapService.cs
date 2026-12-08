using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using OpenWeatherMapSharp.Models;
using OpenWeatherMapSharp.Models.Enums;
using OpenWeatherMapSharp.Utils;

namespace OpenWeatherMapSharp
{
    /// <summary>
    /// Provides access to the OpenWeatherMap API 
    /// for retrieving weather and geolocation data.
    /// </summary>
    /// <remarks>
    /// Uses the free Current Weather, 5 day / 3 hour Forecast, Geocoding, and
    /// Air Pollution APIs. Resolve names with the Geocoding API before requesting
    /// weather by coordinates; the built-in city lookup is deprecated by OpenWeather.
    /// A caller-supplied HTTP client is never disposed by this service.
    /// </remarks>
    public class OpenWeatherMapService : ICancellableOpenWeatherMapService
    {
        private static readonly HttpClient SharedHttpClient = new HttpClient();

        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenWeatherMapService"/> class with the specified API key.
        /// </summary>
        /// <param name="apiKey">Your OpenWeatherMap API key.</param>
        /// <exception cref="ArgumentNullException"><paramref name="apiKey"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="apiKey"/> is empty or whitespace.</exception>
        public OpenWeatherMapService(string apiKey)
            : this(apiKey, SharedHttpClient)
        {
        }

        /// <summary>
        /// Initializes a service using a caller-owned HTTP client, allowing connection
        /// pooling, custom handlers, and deterministic testing without network access.
        /// </summary>
        /// <param name="apiKey">Your OpenWeatherMap API key, encoded as a query parameter.</param>
        /// <param name="httpClient">
        /// The client used for all requests. The caller retains responsibility for its lifetime.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="apiKey"/> or <paramref name="httpClient"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="apiKey"/> is empty or whitespace.</exception>
        public OpenWeatherMapService(string apiKey, HttpClient httpClient)
        {
            RequestValidation.Text(apiKey, nameof(apiKey));
            _apiKey = Uri.EscapeDataString(apiKey);
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        /// <inheritdoc/>
        public Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
            double latitude,
            double longitude,
            LanguageCode language = LanguageCode.EN,
            Unit unit = Unit.Standard)
            => GetWeatherAsync(latitude, longitude, language, unit, CancellationToken.None);

        /// <inheritdoc cref="ICancellableOpenWeatherMapService.GetWeatherAsync(double, double, LanguageCode, Unit, CancellationToken)"/>
        public Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
            double latitude, double longitude, LanguageCode language, Unit unit, CancellationToken cancellationToken)
        {
            RequestValidation.Coordinates(latitude, longitude);
            RequestValidation.WeatherOptions(language, unit);
            string url = string.Format(CultureInfo.InvariantCulture,
                Statics.WeatherCoordinatesUri,
                latitude,
                longitude,
                unit.ToString("G").ToLowerInvariant(),
                language.ToString("G").ToLowerInvariant(),
                _apiKey);

            return HttpService.GetDataAsync<WeatherRoot>(_httpClient, url, cancellationToken);
        }

        /// <inheritdoc/>
        [Obsolete("API requests by city name, ZIP code, and city ID are deprecated. They are still supported, but no longer maintained or updated.")]
        public Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
            string city,
            LanguageCode language = LanguageCode.EN,
            Unit unit = Unit.Standard)
            => GetWeatherAsync(city, language, unit, CancellationToken.None);

        /// <inheritdoc cref="ICancellableOpenWeatherMapService.GetWeatherAsync(string, LanguageCode, Unit, CancellationToken)"/>
        [Obsolete("Built-in city lookups are deprecated. Use geocoding followed by coordinates.")]
        public Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
            string city, LanguageCode language, Unit unit, CancellationToken cancellationToken)
        {
            RequestValidation.Text(city, nameof(city));
            RequestValidation.WeatherOptions(language, unit);
            string url = string.Format(CultureInfo.InvariantCulture,
                Statics.WeatherCityUri,
                Uri.EscapeDataString(city),
                unit.ToString("G").ToLowerInvariant(),
                language.ToString("G").ToLowerInvariant(),
                _apiKey);

            return HttpService.GetDataAsync<WeatherRoot>(_httpClient, url, cancellationToken);
        }

        /// <inheritdoc/>
        [Obsolete("API requests by city name, ZIP code, and city ID are deprecated. They are still supported, but no longer maintained or updated.")]
        public Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
            int cityId,
            LanguageCode language = LanguageCode.EN,
            Unit unit = Unit.Standard)
            => GetWeatherAsync(cityId, language, unit, CancellationToken.None);

        /// <inheritdoc cref="ICancellableOpenWeatherMapService.GetWeatherAsync(int, LanguageCode, Unit, CancellationToken)"/>
        [Obsolete("Built-in city lookups are deprecated. Use geocoding followed by coordinates.")]
        public Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
            int cityId, LanguageCode language, Unit unit, CancellationToken cancellationToken)
        {
            RequestValidation.CityId(cityId, nameof(cityId));
            RequestValidation.WeatherOptions(language, unit);
            string url = string.Format(CultureInfo.InvariantCulture,
                Statics.WeatherIdUri,
                cityId,
                unit.ToString("G").ToLowerInvariant(),
                language.ToString("G").ToLowerInvariant(),
                _apiKey);

            return HttpService.GetDataAsync<WeatherRoot>(_httpClient, url, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
            double latitude,
            double longitude,
            LanguageCode language = LanguageCode.EN,
            Unit unit = Unit.Standard)
            => GetForecastAsync(latitude, longitude, language, unit, CancellationToken.None);

        /// <inheritdoc cref="ICancellableOpenWeatherMapService.GetForecastAsync(double, double, LanguageCode, Unit, CancellationToken)"/>
        public Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
            double latitude, double longitude, LanguageCode language, Unit unit, CancellationToken cancellationToken)
        {
            RequestValidation.Coordinates(latitude, longitude);
            RequestValidation.WeatherOptions(language, unit);
            string url = string.Format(CultureInfo.InvariantCulture,
                Statics.ForecastCoordinatesUri,
                latitude,
                longitude,
                unit.ToString("G").ToLowerInvariant(),
                language.ToString("G").ToLowerInvariant(),
                _apiKey);

            return HttpService.GetDataAsync<ForecastRoot>(_httpClient, url, cancellationToken);
        }

        /// <inheritdoc/>
        [Obsolete("API requests by city name, ZIP code, and city ID are deprecated. They are still supported, but no longer maintained or updated.")]
        public Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
            string city,
            LanguageCode language = LanguageCode.EN,
            Unit unit = Unit.Standard)
            => GetForecastAsync(city, language, unit, CancellationToken.None);

        /// <inheritdoc cref="ICancellableOpenWeatherMapService.GetForecastAsync(string, LanguageCode, Unit, CancellationToken)"/>
        [Obsolete("Built-in city lookups are deprecated. Use geocoding followed by coordinates.")]
        public Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
            string city, LanguageCode language, Unit unit, CancellationToken cancellationToken)
        {
            RequestValidation.Text(city, nameof(city));
            RequestValidation.WeatherOptions(language, unit);
            string url = string.Format(CultureInfo.InvariantCulture,
                Statics.ForecastCityUri,
                Uri.EscapeDataString(city),
                unit.ToString("G").ToLowerInvariant(),
                language.ToString("G").ToLowerInvariant(),
                _apiKey);

            return HttpService.GetDataAsync<ForecastRoot>(_httpClient, url, cancellationToken);
        }

        /// <inheritdoc/>
        [Obsolete("API requests by city name, ZIP code, and city ID are deprecated. They are still supported, but no longer maintained or updated.")]
        public Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
            int id,
            LanguageCode language = LanguageCode.EN,
            Unit unit = Unit.Standard)
            => GetForecastAsync(id, language, unit, CancellationToken.None);

        /// <inheritdoc cref="ICancellableOpenWeatherMapService.GetForecastAsync(int, LanguageCode, Unit, CancellationToken)"/>
        [Obsolete("Built-in city lookups are deprecated. Use geocoding followed by coordinates.")]
        public Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
            int id, LanguageCode language, Unit unit, CancellationToken cancellationToken)
        {
            RequestValidation.CityId(id, nameof(id));
            RequestValidation.WeatherOptions(language, unit);
            string url = string.Format(CultureInfo.InvariantCulture,
                Statics.ForecastIdUri,
                id,
                unit.ToString("G").ToLowerInvariant(),
                language.ToString("G").ToLowerInvariant(),
                _apiKey);

            return HttpService.GetDataAsync<ForecastRoot>(_httpClient, url, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<OpenWeatherMapServiceResponse<List<GeocodeInfo>>> GetLocationByNameAsync(string query, int limit = 5)
            => GetLocationByNameAsync(query, limit, CancellationToken.None);

        /// <inheritdoc cref="ICancellableOpenWeatherMapService.GetLocationByNameAsync"/>
        public Task<OpenWeatherMapServiceResponse<List<GeocodeInfo>>> GetLocationByNameAsync(
            string query, int limit, CancellationToken cancellationToken)
        {
            RequestValidation.Text(query, nameof(query));
            RequestValidation.Limit(limit);
            string url = string.Format(CultureInfo.InvariantCulture, Statics.GeocodeLocationUri,
                Uri.EscapeDataString(query), limit, _apiKey);
            return HttpService.GetDataAsync<List<GeocodeInfo>>(_httpClient, url, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<OpenWeatherMapServiceResponse<GeocodeZipInfo>> GetLocationByZipAsync(string zipCode)
            => GetLocationByZipAsync(zipCode, CancellationToken.None);

        /// <inheritdoc cref="ICancellableOpenWeatherMapService.GetLocationByZipAsync"/>
        public Task<OpenWeatherMapServiceResponse<GeocodeZipInfo>> GetLocationByZipAsync(
            string zipCode, CancellationToken cancellationToken)
        {
            RequestValidation.Text(zipCode, nameof(zipCode));
            string url = string.Format(CultureInfo.InvariantCulture, Statics.GeocodeZipUri,
                Uri.EscapeDataString(zipCode), _apiKey);
            return HttpService.GetDataAsync<GeocodeZipInfo>(_httpClient, url, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<OpenWeatherMapServiceResponse<List<GeocodeInfo>>> GetLocationByLatLonAsync(double latitude, double longitude, int limit = 5)
            => GetLocationByLatLonAsync(latitude, longitude, limit, CancellationToken.None);

        /// <inheritdoc cref="ICancellableOpenWeatherMapService.GetLocationByLatLonAsync"/>
        public Task<OpenWeatherMapServiceResponse<List<GeocodeInfo>>> GetLocationByLatLonAsync(
            double latitude, double longitude, int limit, CancellationToken cancellationToken)
        {
            RequestValidation.Coordinates(latitude, longitude);
            RequestValidation.Limit(limit);
            string url = string.Format(CultureInfo.InvariantCulture, Statics.GeocodeReverseUri, latitude, longitude, limit, _apiKey);
            return HttpService.GetDataAsync<List<GeocodeInfo>>(_httpClient, url, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionAsync(double latitude, double longitude)
            => GetAirPollutionAsync(latitude, longitude, CancellationToken.None);

        /// <inheritdoc cref="ICancellableOpenWeatherMapService.GetAirPollutionAsync"/>
        public Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionAsync(
            double latitude, double longitude, CancellationToken cancellationToken)
        {
            RequestValidation.Coordinates(latitude, longitude);
            string url = string.Format(CultureInfo.InvariantCulture, Statics.AirPollutionCoordinatesUri, latitude, longitude, _apiKey);
            return HttpService.GetDataAsync<AirPollutionRoot>(_httpClient, url, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionForecastAsync(double latitude, double longitude)
            => GetAirPollutionForecastAsync(latitude, longitude, CancellationToken.None);

        /// <inheritdoc cref="ICancellableOpenWeatherMapService.GetAirPollutionForecastAsync"/>
        public Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionForecastAsync(
            double latitude, double longitude, CancellationToken cancellationToken)
        {
            RequestValidation.Coordinates(latitude, longitude);
            string url = string.Format(CultureInfo.InvariantCulture, Statics.AirPollutionCoordinatesForecastUri, latitude, longitude, _apiKey);
            return HttpService.GetDataAsync<AirPollutionRoot>(_httpClient, url, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionHistoryAsync(double latitude, double longitude, DateTime start, DateTime end)
            => GetAirPollutionHistoryAsync(latitude, longitude, start, end, CancellationToken.None);

        /// <inheritdoc cref="ICancellableOpenWeatherMapService.GetAirPollutionHistoryAsync"/>
        public Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionHistoryAsync(
            double latitude, double longitude, DateTime start, DateTime end, CancellationToken cancellationToken)
        {
            RequestValidation.Coordinates(latitude, longitude);
            RequestValidation.History(start, end);
            string url = string.Format(CultureInfo.InvariantCulture, Statics.AirPollutionCoordinatesHistoryUri, latitude, longitude, start.ToUnixTimestamp(), end.ToUnixTimestamp(), _apiKey);
            return HttpService.GetDataAsync<AirPollutionRoot>(_httpClient, url, cancellationToken);
        }
    }
}
