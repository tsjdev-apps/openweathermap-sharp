using System.Collections.Generic;
using OpenWeatherMapSharp.Models;

namespace OpenWeatherMapSharp.Utils
{
    /// <summary>
    /// Resolves optional weather icons consistently for current weather and forecast entries.
    /// Missing lists, empty lists, and missing icon codes represent unavailable icons,
    /// rather than an invalid image URL or an index-out-of-range exception.
    /// </summary>
    internal static class WeatherIcon
    {
        internal static string? GetName(List<WeatherInfo>? conditions)
        {
            string? name = conditions != null && conditions.Count > 0 ? conditions[0]?.Icon : null;
            return string.IsNullOrWhiteSpace(name) ? null : name;
        }

        internal static string? GetUrl(string? name, string sizeSuffix)
            => string.IsNullOrWhiteSpace(name) ? null : $"https://openweathermap.org/img/wn/{name}{sizeSuffix}.png";
    }
}
