using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using OpenWeatherMapSharp.Models;

namespace OpenWeatherMapSharp.Utils
{
    /// <summary>
    /// Provides internal HTTP functionality 
    /// for retrieving and deserializing 
    /// OpenWeatherMap API responses.
    /// </summary>
    /// <remarks>
    /// Expected HTTP, timeout, and JSON errors are returned through the service response.
    /// Caller cancellation propagates as OperationCanceledException rather than an API failure.
    /// Programming errors are not swallowed. HTTP responses are disposed after reading;
    /// the supplied client remains available for subsequent requests.
    /// </remarks>
    internal static class HttpService
    {
        private static readonly JsonSerializerOptions defaultJsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        /// <summary>
        /// Sends an HTTP GET request to the 
        /// specified URL and deserializes the 
        /// JSON response into the specified class.
        /// </summary>
        /// <typeparam name="TClass">
        /// The type to deserialize the response into.
        /// </typeparam>
        /// <param name="url">
        /// The URL to send the request to.</param>
        /// <param name="client">The caller-owned client used to send the request.</param>
        /// <param name="cancellationToken">Cancels the HTTP operation and propagates caller cancellation.</param>
        /// <returns>
        /// A task representing the asynchronous operation. 
        /// The result contains a wrapped response with 
        /// either data or an error message.
        /// </returns>
        internal static async Task<OpenWeatherMapServiceResponse<TClass>> GetDataAsync<TClass>(
            HttpClient client, string url, CancellationToken cancellationToken) where TClass : class
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                using (HttpResponseMessage response = await client.GetAsync(url, cancellationToken).ConfigureAwait(false))
                {
                    string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    cancellationToken.ThrowIfCancellationRequested();

                    if (!response.IsSuccessStatusCode)
                    {
                        return new OpenWeatherMapServiceResponse<TClass>
                        {
                            IsSuccess = false,
                            Error = $"HTTP {(int)response.StatusCode} ({response.ReasonPhrase}): {json}"
                        };
                    }

                    if (string.IsNullOrWhiteSpace(json))
                    {
                        return new OpenWeatherMapServiceResponse<TClass>
                        {
                            IsSuccess = false,
                            Error = "Empty response received from server."
                        };
                    }

                    TClass? data = JsonSerializer.Deserialize<TClass>(json, defaultJsonSerializerOptions);
                    if (data == null)
                    {
                        return new OpenWeatherMapServiceResponse<TClass>
                        {
                            IsSuccess = false,
                            Error = "A JSON null response was received from server."
                        };
                    }

                    return new OpenWeatherMapServiceResponse<TClass>
                    {
                        IsSuccess = true,
                        Response = data
                    };
                }
            }
            catch (HttpRequestException)
            {
                return new OpenWeatherMapServiceResponse<TClass>
                {
                    IsSuccess = false,
                    Error = "The HTTP request failed. Check connectivity and the configured HttpClient."
                };
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return new OpenWeatherMapServiceResponse<TClass>
                {
                    IsSuccess = false,
                    Error = "The HTTP request timed out or was canceled."
                };
            }
            catch (JsonException ex)
            {
                return new OpenWeatherMapServiceResponse<TClass>
                {
                    IsSuccess = false,
                    Error = $"Invalid JSON response: {ex.Message}"
                };
            }
        }
    }
}
