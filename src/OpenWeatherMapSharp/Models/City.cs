using System;
using System.Text.Json.Serialization;
using OpenWeatherMapSharp.Utils;

namespace OpenWeatherMapSharp.Models
{
    /// <summary>
    /// Represents basic city information, 
    /// including coordinates, country, 
    /// population, and sunrise/sunset times.
    /// </summary>
    /// <remarks>
    /// Appears once at the root of a five-day forecast response. Geographic coordinates
    /// identify the forecast location; timezone is an offset in seconds, not a time-zone
    /// identifier. Sunrise and sunset values are Unix seconds and remain UTC.
    /// </remarks>
    public class City
    {
        /// <summary>
        /// The unique city ID as defined 
        /// by OpenWeatherMap.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>
        /// The name of the city.
        /// </summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Geographic coordinates 
        /// (latitude and longitude) of the city.
        /// </summary>
        [JsonPropertyName("coord")]
        public Coordinates? Coordinates { get; set; }

        /// <summary>
        /// ISO 3166 country code (e.g., "GB", "JP").
        /// </summary>
        [JsonPropertyName("country")]
        public string? Country { get; set; }

        /// <summary>
        /// Total population of the city.
        /// </summary>
        [JsonPropertyName("population")]
        public int Population { get; set; }

        /// <summary>
        /// Offset from UTC in seconds for the forecast location. Unix timestamps
        /// remain UTC; apply this offset only when displaying local city times.
        /// </summary>
        [JsonPropertyName("timezone")]
        public int Timezone { get; set; }

        /// <summary>
        /// Sunrise time in Unix timestamp format (UTC).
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
        /// Sunset time in Unix timestamp format (UTC).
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
