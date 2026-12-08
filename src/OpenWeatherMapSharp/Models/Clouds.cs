using System.Text.Json.Serialization;

namespace OpenWeatherMapSharp.Models
{
    /// <summary>
    /// Represents cloud coverage information.
    /// </summary>
    /// <remarks>
    /// Used by current weather and forecast responses. Cloudiness expresses the
    /// fraction of sky covered by clouds as a percentage, independently of the
    /// temperature unit system selected for the request.
    /// </remarks>
    public class Clouds
    {
        /// <summary>
        /// Cloudiness percentage (0–100).
        /// </summary>
        [JsonPropertyName("all")]
        public int Cloudiness { get; set; }
    }
}
