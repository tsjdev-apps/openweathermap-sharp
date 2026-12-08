using System;
using System.Text.Json.Serialization;
using OpenWeatherMapSharp.Utils;

namespace OpenWeatherMapSharp.Models
{
    /// <summary>
    /// Represents a single entry of air quality data, 
    /// including AQI, components, and timestamp.
    /// </summary>
    /// <remarks>
    /// The timestamp describes a current measurement, forecast hour, or historical
    /// measurement depending on the endpoint. Pollutant concentrations always use
    /// micrograms per cubic meter and the AQI uses OpenWeather's five-level scale.
    /// </remarks>
    public class AirPollutionEntry
    {
        /// <summary>
        /// Main air quality index (AQI).
        /// </summary>
        [JsonPropertyName("main")]
        public AirPollutionIndex? AQI { get; set; }

        /// <summary>
        /// Concentrations of individual air components.
        /// </summary>
        [JsonPropertyName("components")]
        public AirPollutionComponents? Components { get; set; }

        /// <summary>
        /// Timestamp of the measurement (Unix time in seconds).
        /// </summary>
        [JsonPropertyName("dt")]
        public long DateUnix { get; set; }

        /// <summary>
        /// Timestamp of the weather data as a 
        /// UTC <see cref="DateTime"/>.
        /// </summary>
        [JsonIgnore]
        public DateTime Date
            => DateUnix.ToDateTime();
    }
}
