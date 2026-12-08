using System.Text.Json.Serialization;

namespace OpenWeatherMapSharp.Models
{
    /// <summary>
    /// Represents the air quality index (AQI) value.
    /// </summary>
    /// <remarks>
    /// OpenWeather assigns one of five qualitative levels based on pollutant
    /// concentrations. This value must not be interpreted as a numerical AQI
    /// from a different national or regional air-quality standard.
    /// </remarks>
    public class AirPollutionIndex
    {
        /// <summary>
        /// OpenWeather Air Quality Index: 1 = Good, 2 = Fair, 3 = Moderate,
        /// 4 = Poor, 5 = Very Poor. This scale is not the US EPA AQI scale.
        /// </summary>
        [JsonPropertyName("aqi")]
        public int Index { get; set; }
    }
}
