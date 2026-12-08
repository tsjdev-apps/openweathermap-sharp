using System.Text.Json.Serialization;

namespace OpenWeatherMapSharp.Models
{
    /// <summary>
    /// Represents wind-related weather data, 
    /// including speed, direction, and gusts.
    /// </summary>
    /// <remarks>
    /// Shared by current weather and forecast entries. Standard and metric requests
    /// return meters per second; imperial requests return miles per hour. Gusts
    /// may be omitted by the API, in which case Gust is null.
    /// </remarks>
    public class Wind
    {
        /// <summary>
        /// Wind speed.
        /// Units — Default and Metric:
        /// meters/second, Imperial: miles/hour.
        /// </summary>
        [JsonPropertyName("speed")]
        public double Speed { get; set; }

        /// <summary>
        /// Wind direction in 
        /// meteorological degrees (0°–360°).
        /// </summary>
        [JsonPropertyName("deg")]
        public double Degrees { get; set; }

        /// <summary>
        /// Wind gust speed.
        /// Units — Default and Metric:
        /// meters/second, Imperial: miles/hour.
        /// </summary>
        [JsonPropertyName("gust")]
        public double? Gust { get; set; }
    }
}
