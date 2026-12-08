using System;

namespace OpenWeatherMapSharp.Utils
{
    /// <summary>
    /// Validates shared OpenWeather request constraints before any network operation.
    /// Invalid caller input is reported as an argument exception, not as a failed
    /// remote response. Historical time ranges use explicit UTC to avoid host-dependent conversion.
    /// </summary>
    internal static class RequestValidation
    {
        internal static void Text(string? value, string parameterName)
        {
            if (value == null)
            {
                throw new ArgumentNullException(parameterName);
            }

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("The value must not be empty or whitespace.", parameterName);
            }
        }

        internal static void Coordinates(double latitude, double longitude)
        {
            if (double.IsNaN(latitude) || double.IsInfinity(latitude) || latitude < -90 || latitude > 90)
            {
                throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be finite and between -90 and 90 degrees.");
            }

            if (double.IsNaN(longitude) || double.IsInfinity(longitude) || longitude < -180 || longitude > 180)
            {
                throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be finite and between -180 and 180 degrees.");
            }
        }

        internal static void Limit(int limit)
        {
            if (limit < 1 || limit > 5)
            {
                throw new ArgumentOutOfRangeException(nameof(limit), "Geocoding supports between one and five results.");
            }
        }

        internal static void CityId(int cityId, string parameterName)
        {
            if (cityId <= 0)
            {
                throw new ArgumentOutOfRangeException(parameterName, "A city ID must be positive.");
            }
        }

        internal static void WeatherOptions(Models.Enums.LanguageCode language, Models.Enums.Unit unit)
        {
            if (!Enum.IsDefined(typeof(Models.Enums.LanguageCode), language))
            {
                throw new ArgumentOutOfRangeException(nameof(language), "The language code is not supported.");
            }

            if (!Enum.IsDefined(typeof(Models.Enums.Unit), unit))
            {
                throw new ArgumentOutOfRangeException(nameof(unit), "The unit system is not supported.");
            }
        }

        internal static void History(DateTime start, DateTime end)
        {
            if (start.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException("The start time must explicitly use UTC.", nameof(start));
            }

            if (end.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException("The end time must explicitly use UTC.", nameof(end));
            }

            if (start < new DateTime(2020, 11, 27, 0, 0, 0, DateTimeKind.Utc))
            {
                throw new ArgumentOutOfRangeException(nameof(start), "Air pollution history starts on November 27, 2020.");
            }

            if (end <= start)
            {
                throw new ArgumentOutOfRangeException(nameof(end), "The end time must be after the start time.");
            }
        }
    }
}
