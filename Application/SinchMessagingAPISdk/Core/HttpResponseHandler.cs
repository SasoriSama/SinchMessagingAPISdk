using SinchMessagingAPISdk.Exceptions;
using System.Net;

namespace SinchMessagingAPISdk.Core
{
    internal class HttpResponseHandler : IHttpResponseHandler
    {
        public async Task EnsureSuccessOrThrowAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return;

            var content = await response.Content.ReadAsStringAsync();

            var message = response.StatusCode switch
            {
                HttpStatusCode.BadRequest => $"Bad Request: {content}",
                HttpStatusCode.Unauthorized => "Unauthorized: Invalid or missing API key.",
                HttpStatusCode.NotFound => "Not Found: The resource does not exist.",
                HttpStatusCode.InternalServerError => "Server error occurred.",
                _ => $"Unexpected error ({(int)response.StatusCode}): {content}"
            };

            throw new ApiException(response.StatusCode, message, content);
        }
    }
}
