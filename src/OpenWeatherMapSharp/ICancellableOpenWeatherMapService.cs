using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenWeatherMapSharp.Models;
using OpenWeatherMapSharp.Models.Enums;

namespace OpenWeatherMapSharp
{
    /// <summary>
    /// Extends the original service contract with per-request cancellation without
    /// requiring existing IOpenWeatherMapService implementations to add members.
    /// Caller cancellation propagates as OperationCanceledException; HTTP timeouts
    /// remain failed service responses. Cancellation tokens are required on these overloads.
    /// </summary>
    public interface ICancellableOpenWeatherMapService : IOpenWeatherMapService
    {
        /// <inheritdoc cref="IOpenWeatherMapService.GetWeatherAsync(double, double, LanguageCode, Unit)"/>
        /// <param name="latitude">Latitude in decimal degrees, from -90 through 90.</param>
        /// <param name="longitude">Longitude in decimal degrees, from -180 through 180.</param>
        /// <param name="language">A supported response language.</param>
        /// <param name="unit">A supported measurement system.</param>
        /// <param name="cancellationToken">Cancels this request without affecting other requests.</param>
        Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
            double latitude, double longitude, LanguageCode language, Unit unit, CancellationToken cancellationToken);

        /// <inheritdoc cref="IOpenWeatherMapService.GetWeatherAsync(string, LanguageCode, Unit)"/>
        /// <param name="city">A nonempty city name.</param>
        /// <param name="language">A supported response language.</param>
        /// <param name="unit">A supported measurement system.</param>
        /// <param name="cancellationToken">Cancels this request without affecting other requests.</param>
        [Obsolete("Built-in city lookups are deprecated. Use geocoding followed by coordinates.")]
        Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
            string city, LanguageCode language, Unit unit, CancellationToken cancellationToken);

        /// <inheritdoc cref="IOpenWeatherMapService.GetWeatherAsync(int, LanguageCode, Unit)"/>
        /// <param name="cityId">A positive OpenWeather city identifier.</param>
        /// <param name="language">A supported response language.</param>
        /// <param name="unit">A supported measurement system.</param>
        /// <param name="cancellationToken">Cancels this request without affecting other requests.</param>
        [Obsolete("Built-in city lookups are deprecated. Use geocoding followed by coordinates.")]
        Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
            int cityId, LanguageCode language, Unit unit, CancellationToken cancellationToken);

        /// <inheritdoc cref="IOpenWeatherMapService.GetForecastAsync(double, double, LanguageCode, Unit)"/>
        /// <param name="latitude">Latitude in decimal degrees, from -90 through 90.</param>
        /// <param name="longitude">Longitude in decimal degrees, from -180 through 180.</param>
        /// <param name="language">A supported response language.</param>
        /// <param name="unit">A supported measurement system.</param>
        /// <param name="cancellationToken">Cancels this request without affecting other requests.</param>
        Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
            double latitude, double longitude, LanguageCode language, Unit unit, CancellationToken cancellationToken);

        /// <inheritdoc cref="IOpenWeatherMapService.GetForecastAsync(string, LanguageCode, Unit)"/>
        /// <param name="city">A nonempty city name.</param>
        /// <param name="language">A supported response language.</param>
        /// <param name="unit">A supported measurement system.</param>
        /// <param name="cancellationToken">Cancels this request without affecting other requests.</param>
        [Obsolete("Built-in city lookups are deprecated. Use geocoding followed by coordinates.")]
        Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
            string city, LanguageCode language, Unit unit, CancellationToken cancellationToken);

        /// <inheritdoc cref="IOpenWeatherMapService.GetForecastAsync(int, LanguageCode, Unit)"/>
        /// <param name="cityId">A positive OpenWeather city identifier.</param>
        /// <param name="language">A supported response language.</param>
        /// <param name="unit">A supported measurement system.</param>
        /// <param name="cancellationToken">Cancels this request without affecting other requests.</param>
        [Obsolete("Built-in city lookups are deprecated. Use geocoding followed by coordinates.")]
        Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
            int cityId, LanguageCode language, Unit unit, CancellationToken cancellationToken);

        /// <inheritdoc cref="IOpenWeatherMapService.GetLocationByNameAsync"/>
        /// <param name="query">A nonempty city name with optional state and country suffixes.</param>
        /// <param name="limit">The maximum number of results, from one through five.</param>
        /// <param name="cancellationToken">Cancels this request without affecting other requests.</param>
        Task<OpenWeatherMapServiceResponse<List<GeocodeInfo>>> GetLocationByNameAsync(
            string query, int limit, CancellationToken cancellationToken);

        /// <inheritdoc cref="IOpenWeatherMapService.GetLocationByZipAsync"/>
        /// <param name="zipCode">A nonempty postal code with an optional country suffix.</param>
        /// <param name="cancellationToken">Cancels this request without affecting other requests.</param>
        Task<OpenWeatherMapServiceResponse<GeocodeZipInfo>> GetLocationByZipAsync(
            string zipCode, CancellationToken cancellationToken);

        /// <inheritdoc cref="IOpenWeatherMapService.GetLocationByLatLonAsync"/>
        /// <param name="latitude">Latitude in decimal degrees, from -90 through 90.</param>
        /// <param name="longitude">Longitude in decimal degrees, from -180 through 180.</param>
        /// <param name="limit">The maximum number of results, from one through five.</param>
        /// <param name="cancellationToken">Cancels this request without affecting other requests.</param>
        Task<OpenWeatherMapServiceResponse<List<GeocodeInfo>>> GetLocationByLatLonAsync(
            double latitude, double longitude, int limit, CancellationToken cancellationToken);

        /// <inheritdoc cref="IOpenWeatherMapService.GetAirPollutionAsync"/>
        /// <param name="latitude">Latitude in decimal degrees, from -90 through 90.</param>
        /// <param name="longitude">Longitude in decimal degrees, from -180 through 180.</param>
        /// <param name="cancellationToken">Cancels this request without affecting other requests.</param>
        Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionAsync(
            double latitude, double longitude, CancellationToken cancellationToken);

        /// <inheritdoc cref="IOpenWeatherMapService.GetAirPollutionForecastAsync"/>
        /// <param name="latitude">Latitude in decimal degrees, from -90 through 90.</param>
        /// <param name="longitude">Longitude in decimal degrees, from -180 through 180.</param>
        /// <param name="cancellationToken">Cancels this request without affecting other requests.</param>
        Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionForecastAsync(
            double latitude, double longitude, CancellationToken cancellationToken);

        /// <inheritdoc cref="IOpenWeatherMapService.GetAirPollutionHistoryAsync"/>
        /// <param name="latitude">Latitude in decimal degrees, from -90 through 90.</param>
        /// <param name="longitude">Longitude in decimal degrees, from -180 through 180.</param>
        /// <param name="start">Explicit UTC start, on or after November 27, 2020.</param>
        /// <param name="end">Explicit UTC end, strictly later than start.</param>
        /// <param name="cancellationToken">Cancels this request without affecting other requests.</param>
        Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionHistoryAsync(
            double latitude, double longitude, DateTime start, DateTime end, CancellationToken cancellationToken);
    }
}
