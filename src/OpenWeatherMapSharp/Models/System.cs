using System;
using System.Text.Json.Serialization;
using OpenWeatherMapSharp.Utils;

namespace OpenWeatherMapSharp.Models
{
    /// <summary>
    /// Contains system-related metadata 
    /// from the OpenWeatherMap API response.
    /// </summary>
    /// <remarks>
    /// Current weather supplies country and sunrise/sunset metadata; forecast entries
    /// supply the part-of-day code instead. Fields not present in the selected endpoint
    /// retain their default values. Unix timestamps and computed times are UTC.
    /// </remarks>
    public class System
    {
        /// <summary>
        /// Internal parameter used by the API.
        /// </summary>
        [JsonPropertyName("type")]
        public int? Type { get; set; }

        /// <summary>
        /// Internal system identifier.
        /// </summary>
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        /// <summary>
        /// Internal message value, when supplied by the Current Weather API.
        /// This is metadata and must not be interpreted as a weather measurement.
        /// </summary>
        [JsonPropertyName("message")]
        public double? Message { get; set; }

        /// <summary>
        /// Forecast part of day: "d" for daytime or "n" for nighttime.
        /// This field belongs to forecast entries and is absent from current weather.
        /// </summary>
        [JsonPropertyName("pod")]
        public string? PartOfDay { get; set; }

        /// <summary>
        /// Country code (ISO 3166 format), 
        /// e.g., "GB", "JP".
        /// </summary>
        [JsonPropertyName("country")]
        public string? Country { get; set; }

        /// <summary>
        /// Sunrise time as a Unix timestamp (UTC).
        /// </summary>
        [JsonPropertyName("sunrise")]
        public long? SunriseUnix { get; set; }

        /// <summary>
        /// Sunrise time converted to a 
        /// UTC <see cref="DateTime"/>.
        /// </summary>
        [JsonIgnore]
        public DateTime? Sunrise
            => SunriseUnix?.ToDateTime();

        /// <summary>
        /// Sunset time as a Unix timestamp (UTC).
        /// </summary>
        [JsonPropertyName("sunset")]
        public long? SunsetUnix { get; set; }

        /// <summary>
        /// Sunset time converted to a 
        /// UTC <see cref="DateTime"/>.
        /// </summary>
        [JsonIgnore]
        public DateTime? Sunset
            => SunsetUnix?.ToDateTime();
    }
}
