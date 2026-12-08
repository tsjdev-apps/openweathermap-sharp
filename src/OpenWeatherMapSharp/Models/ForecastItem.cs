using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using OpenWeatherMapSharp.Utils;

namespace OpenWeatherMapSharp.Models
{
    /// <summary>
    /// Represents a single forecast entry 
    /// containing weather data for a 
    /// specific point in time.
    /// </summary>
    /// <remarks>
    /// Each entry represents one three-hour step of the five-day forecast.
    /// Rain and snow volumes use the "3h" field, and precipitation probability
    /// ranges from zero to one. Unreported precipitation properties can be null.
    /// </remarks>
    public class ForecastItem
    {
        /// <summary>
        /// Main weather parameters such as 
        /// temperature, pressure, and humidity.
        /// </summary>
        [JsonPropertyName("main")]
        public Main? MainWeather { get; set; }

        /// <summary>
        /// A list of weather conditions 
        /// (e.g., rain, clouds, clear sky).
        /// </summary>
        [JsonPropertyName("weather")]
        public List<WeatherInfo>? WeatherInfos { get; set; }

        /// <summary>
        /// Cloud coverage information.
        /// </summary>
        [JsonPropertyName("clouds")]
        public Clouds? Clouds { get; set; }

        /// <summary>
        /// Wind speed and direction information.
        /// </summary>
        [JsonPropertyName("wind")]
        public Wind? Wind { get; set; }

        /// <summary>
        /// Average visibility in meters.
        /// </summary>
        [JsonPropertyName("visibility")]
        public double? Visibility { get; set; }

        /// <summary>
        /// Probability of precipitation (0.0–1.0).
        /// </summary>
        [JsonPropertyName("pop")]
        public double Probability { get; set; }

        /// <summary>
        /// Rain volume information.
        /// </summary>
        [JsonPropertyName("rain")]
        public Volume? Rain { get; set; }

        /// <summary>
        /// Snow volume information.
        /// </summary>
        [JsonPropertyName("snow")]
        public Volume? Snow { get; set; }

        /// <summary>
        /// Legacy per-entry city information. The Forecast API supplies city details
        /// on <see cref="ForecastRoot.City"/>, not on individual list entries.
        /// </summary>
        [JsonPropertyName("city")]
        public City? City { get; set; }

        /// <summary>
        /// Forecast metadata containing the "d" (day) or "n" (night) part-of-day code.
        /// Unlike current weather system metadata, forecast metadata has no sunrise time.
        /// </summary>
        [JsonPropertyName("sys")]
        public System? System { get; set; }

        /// <summary>
        /// Forecast timestamp formatted by OpenWeather as "yyyy-MM-dd HH:mm:ss" in UTC.
        /// Prefer <see cref="Date"/> for a typed UTC value.
        /// </summary>
        [JsonPropertyName("dt_txt")]
        public string? DateText { get; set; }

        /// <summary>
        /// Forecast time as Unix timestamp (UTC).
        /// </summary>
        [JsonPropertyName("dt")]
        public long DateUnix { get; set; }

        /// <summary>
        /// Forecast time as a 
        /// UTC <see cref="DateTime"/>.
        /// </summary>
        [JsonIgnore]
        public DateTime Date 
            => DateUnix.ToDateTime();

        /// <summary>
        /// Weather icon URL (default size), or null when no icon is available.
        /// </summary>
        [JsonIgnore]
        public string? Icon
            => WeatherIcon.GetUrl(IconName, string.Empty);

        /// <summary>
        /// Weather icon URL (2x resolution), or null when no icon is available.
        /// </summary>
        [JsonIgnore]
        public string? Icon2x
            => WeatherIcon.GetUrl(IconName, "@2x");

        /// <summary>
        /// Weather icon URL (4x resolution), or null when no icon is available.
        /// </summary>
        [JsonIgnore]
        public string? Icon4x
            => WeatherIcon.GetUrl(IconName, "@4x");

        /// <summary>
        /// First weather condition's icon code, or null for missing or empty conditions.
        /// </summary>
        [JsonIgnore]
        public string? IconName
            => WeatherIcon.GetName(WeatherInfos);
    }
}
