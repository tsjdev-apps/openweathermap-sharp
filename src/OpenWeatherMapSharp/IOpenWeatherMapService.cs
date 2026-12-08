using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OpenWeatherMapSharp.Models;
using OpenWeatherMapSharp.Models.Enums;

namespace OpenWeatherMapSharp
{
    /// <summary>
    /// Defines the contract for communicating with the OpenWeatherMap API.
    /// </summary>
    /// <remarks>
    /// Version 5 rejects null or blank request text, undefined language/unit values,
    /// nonpositive city IDs, nonfinite or out-of-range coordinates, and geocoding
    /// limits outside one through five using argument exceptions before sending HTTP.
    /// History requires explicit UTC dates, a start on or after November 27, 2020,
    /// and an end strictly after the start. Use ICancellableOpenWeatherMapService
    /// when a request must support caller cancellation; this original contract is retained.
    /// </remarks>
    public interface IOpenWeatherMapService
    {
        /// <summary>
        /// Gets the five-day weather forecast in three-hour intervals for a location
        /// specified by geographic coordinates, using the free Forecast API.
        /// </summary>
        /// <param name="latitude">Latitude of the location.</param>
        /// <param name="longitude">Longitude of the location.</param>
        /// <param name="language">Language of the response (default: English).</param>
        /// <param name="unit">Unit of measurement (default: Standard).</param>
        /// <returns>A forecast response wrapped in <see cref="OpenWeatherMapServiceResponse{T}"/>.</returns>
        Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
            double latitude,
            double longitude,
            LanguageCode language = LanguageCode.EN,
            Unit unit = Unit.Standard);

        /// <summary>
        /// Gets forecast data based on a city ID.
        /// </summary>
        /// <param name="cityId">The city ID.</param>
        /// <param name="language">Language of the response.</param>
        /// <param name="unit">Unit of measurement.</param>
        /// <returns>A forecast response wrapped in <see cref="OpenWeatherMapServiceResponse{T}"/>.</returns>
        [Obsolete("API requests by city name, zip-code, and city ID are deprecated and no longer maintained.")]
        Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
            int cityId,
            LanguageCode language = LanguageCode.EN,
            Unit unit = Unit.Standard);

        /// <summary>
        /// Gets forecast data based on a city name.
        /// </summary>
        /// <param name="city">The city name.</param>
        /// <param name="language">Language of the response.</param>
        /// <param name="unit">Unit of measurement.</param>
        /// <returns>A forecast response wrapped in <see cref="OpenWeatherMapServiceResponse{T}"/>.</returns>
        [Obsolete("API requests by city name, zip-code, and city ID are deprecated and no longer maintained.")]
        Task<OpenWeatherMapServiceResponse<ForecastRoot>> GetForecastAsync(
            string city,
            LanguageCode language = LanguageCode.EN,
            Unit unit = Unit.Standard);

        /// <summary>
        /// Gets current weather data for a location based on its geographic coordinates.
        /// </summary>
        /// <param name="latitude">Latitude of the location.</param>
        /// <param name="longitude">Longitude of the location.</param>
        /// <param name="language">Language of the response (default: English).</param>
        /// <param name="unit">Unit of measurement (default: Standard).</param>
        /// <returns>A weather response wrapped in <see cref="OpenWeatherMapServiceResponse{T}"/>.</returns>
        Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
            double latitude,
            double longitude,
            LanguageCode language = LanguageCode.EN,
            Unit unit = Unit.Standard);

        /// <summary>
        /// Gets current weather data based on a city ID.
        /// </summary>
        /// <param name="cityId">The city ID.</param>
        /// <param name="language">Language of the response.</param>
        /// <param name="unit">Unit of measurement.</param>
        /// <returns>A weather response wrapped in <see cref="OpenWeatherMapServiceResponse{T}"/>.</returns>
        [Obsolete("API requests by city name, zip-code, and city ID are deprecated and no longer maintained.")]
        Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
            int cityId,
            LanguageCode language = LanguageCode.EN,
            Unit unit = Unit.Standard);

        /// <summary>
        /// Gets current weather data based on a city name.
        /// </summary>
        /// <param name="city">The city name.</param>
        /// <param name="language">Language of the response.</param>
        /// <param name="unit">Unit of measurement.</param>
        /// <returns>A weather response wrapped in <see cref="OpenWeatherMapServiceResponse{T}"/>.</returns>
        [Obsolete("API requests by city name, zip-code, and city ID are deprecated and no longer maintained.")]
        Task<OpenWeatherMapServiceResponse<WeatherRoot>> GetWeatherAsync(
            string city,
            LanguageCode language = LanguageCode.EN,
            Unit unit = Unit.Standard);

        /// <summary>
        /// Gets a list of matching locations for a given query string.
        /// </summary>
        /// <param name="query">City name, optionally followed by US state and ISO country codes, separated by commas.</param>
        /// <param name="limit">The maximum number of results requested (1 through 5; default: 5).</param>
        /// <returns>A response with a list of matching <see cref="GeocodeInfo"/> objects.</returns>
        Task<OpenWeatherMapServiceResponse<List<GeocodeInfo>>> GetLocationByNameAsync(
            string query,
            int limit = 5);

        /// <summary>
        /// Gets geolocation information based on a ZIP or postal code.
        /// </summary>
        /// <param name="zipCode">ZIP/postal code and ISO country code separated by a comma, for example "75172,DE".</param>
        /// <returns>A response containing a <see cref="GeocodeZipInfo"/> object.</returns>
        Task<OpenWeatherMapServiceResponse<GeocodeZipInfo>> GetLocationByZipAsync(
            string zipCode);

        /// <summary>
        /// Gets a list of matching locations for a given pair of coordinates.
        /// </summary>
        /// <param name="latitude">Latitude of the location.</param>
        /// <param name="longitude">Longitude of the location.</param>
        /// <param name="limit">The maximum number of results requested (up to 5; default: 5).</param>
        /// <returns>A response with a list of <see cref="GeocodeInfo"/> objects.</returns>
        Task<OpenWeatherMapServiceResponse<List<GeocodeInfo>>> GetLocationByLatLonAsync(
            double latitude,
            double longitude,
            int limit = 5);

        /// <summary>
        /// Retrieves current air pollution data for a specific location.
        /// </summary>
        /// <param name="latitude">Latitude of the location.</param>
        /// <param name="longitude">Longitude of the location.</param>
        /// <returns>Current air pollution data wrapped in a service response.</returns>
        Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionAsync(
            double latitude,
            double longitude);

        /// <summary>
        /// Retrieves a four-day air pollution forecast with hourly granularity for a specific location.
        /// </summary>
        /// <param name="latitude">Latitude of the location.</param>
        /// <param name="longitude">Longitude of the location.</param>
        /// <returns>Air pollution forecast data wrapped in a service response.</returns>
        Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionForecastAsync(
            double latitude,
            double longitude);

        /// <summary>
        /// Retrieves historical air pollution data for a specific location and time range.
        /// </summary>
        /// <param name="latitude">Latitude of the location.</param>
        /// <param name="longitude">Longitude of the location.</param>
        /// <param name="start">Start of the time range (UTC), on or after November 27, 2020.</param>
        /// <param name="end">End of the time range (UTC).</param>
        /// <returns>Historical air pollution data wrapped in a service response.</returns>
        Task<OpenWeatherMapServiceResponse<AirPollutionRoot>> GetAirPollutionHistoryAsync(
            double latitude,
            double longitude,
            DateTime start,
            DateTime end);
    }
}
