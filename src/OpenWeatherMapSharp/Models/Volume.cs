using System.Text.Json.Serialization;

namespace OpenWeatherMapSharp.Models
{
    /// <summary>
    /// Represents precipitation volume over 
    /// a specific time period.
    /// </summary>
    /// <remarks>
    /// Used for both rain and snow. Current weather reports the "1h" field and
    /// three-hour forecasts report "3h". Precipitation remains in millimeters
    /// for every unit system; unreported periods retain the numeric default.
    /// </remarks>
    public class Volume
    {
        /// <summary>
        /// Precipitation volume for the last 
        /// 1 hour, in millimeters.
        /// </summary>
        [JsonPropertyName("1h")]
        public double OneHour { get; set; }

        /// <summary>
        /// Rain or snow volume over the three-hour forecast interval, in millimeters.
        /// Used by the 5 day / 3 hour Forecast API rather than the current weather API.
        /// </summary>
        [JsonPropertyName("3h")]
        public double ThreeHours { get; set; }
    }
}
