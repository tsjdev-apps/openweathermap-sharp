using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OpenWeatherMapSharp.Models
{
    /// <summary>
    /// Root object representing the air quality response from the API.
    /// </summary>
    /// <remarks>
    /// Contains current measurements, a four-day hourly forecast, or historical
    /// measurements depending on the requested endpoint. Historical data is available
    /// from November 27, 2020. Concentrations use micrograms per cubic meter.
    /// </remarks>
    public class AirPollutionRoot
    {
        /// <summary>
        /// Geographic coordinates of the measurement location.
        /// </summary>
        [JsonPropertyName("coord")]
        public Coordinates? Coordinates { get; set; }

        /// <summary>
        /// List of air pollution measurements in the period returned by the endpoint.
        /// </summary>
        [JsonPropertyName("list")]
        public List<AirPollutionEntry>? Entries { get; set; }
    }
}
