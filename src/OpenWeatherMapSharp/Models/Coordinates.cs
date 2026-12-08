using System.Text.Json.Serialization;

namespace OpenWeatherMapSharp.Models
{
    /// <summary>
    /// Represents the geographic coordinates 
    /// of a location.
    /// </summary>
    /// <remarks>
    /// Maps named "lat" and "lon" fields in weather, forecast-city, and air-pollution
    /// responses. Latitude is measured north or south of the equator and longitude
    /// east or west of Greenwich; both use signed decimal degrees.
    /// </remarks>
    public class Coordinates
    {
        /// <summary>
        /// Longitude of the location, 
        /// in decimal degrees.
        /// </summary>
        [JsonPropertyName("lon")]
        public double Longitude { get; set; }

        /// <summary>
        /// Latitude of the location, 
        /// in decimal degrees.
        /// </summary>
        [JsonPropertyName("lat")]
        public double Latitude { get; set; }
    }
}
