using System.Text.Json.Serialization;

namespace OpenWeatherMapSharp.Models
{
    /// <summary>
    /// Represents detailed weather condition information.
    /// </summary>
    /// <remarks>
    /// Current weather and forecast entries may contain multiple condition objects.
    /// Description follows the requested response language, while Id and Icon
    /// identify OpenWeather's condition and day/night icon independently of language.
    /// </remarks>
    public class WeatherInfo
    {
        /// <summary>
        /// Weather condition ID as 
        /// defined by OpenWeatherMap.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>
        /// Broad category of weather 
        /// conditions (e.g., Rain, Snow, Clouds).
        /// </summary>
        [JsonPropertyName("main")]
        public string? Main { get; set; }

        /// <summary>
        /// More detailed description of 
        /// the weather condition.
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Weather icon ID that can be used 
        /// to retrieve the corresponding icon.
        /// </summary>
        [JsonPropertyName("icon")]
        public string? Icon { get; set; }
    }
}
