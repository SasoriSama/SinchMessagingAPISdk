using Polly;
using Polly.Retry;
using System.Net;
using System.Net.Http.Json;

namespace SinchMessagingAPISdk.Core
{
    public class ApiClientBase
    {
        protected readonly HttpClient _httpClient;
        private readonly IHttpResponseHandler _responseHandler;
        private readonly AsyncRetryPolicy<HttpResponseMessage> _retryPolicy;

        internal ApiClientBase(HttpClient httpClient, IHttpResponseHandler responseHandler)
        {
            _httpClient = httpClient;
            _responseHandler = responseHandler;
            _retryPolicy = Policy.HandleResult<HttpResponseMessage>(m =>
            m.StatusCode == HttpStatusCode.InternalServerError ||
            m.StatusCode == HttpStatusCode.ServiceUnavailable ||
            m.StatusCode == HttpStatusCode.RequestTimeout)
                .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)));
        }

        protected async Task<T?> SendAsync<T>(Func<Task<HttpResponseMessage>> httpCall)
        {
            var response = await _retryPolicy.ExecuteAsync(httpCall);

            await _responseHandler.EnsureSuccessOrThrowAsync(response);

            return await response.Content.ReadFromJsonAsync<T>();
        }

        protected async Task SendAsync(Func<Task<HttpResponseMessage>> httpCall)
        {
            var response = await _retryPolicy.ExecuteAsync(httpCall);

            await _responseHandler.EnsureSuccessOrThrowAsync(response);
        }
    }
}
