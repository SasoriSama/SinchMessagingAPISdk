using System.Net;

namespace SinchMessagingAPISdk.Exceptions
{
    public class ApiException(HttpStatusCode statusCode, string message, string? responseContent = null) : Exception(message)
    {
        public HttpStatusCode StatusCode { get; } = statusCode;

        public string? ResponseContent { get; } = responseContent;
    }
}
