using Moq;
using Moq.Protected;
using System.Net;

namespace SinchMessagingAPISdk.UnitTests.Utils
{
    public static class HttpMessageHandlerMock
    {
        public static void SetupJsonResponse<T>(this Mock<HttpMessageHandler> mockHandler, T payload, HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(payload);
            var httpResponse = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(json)
            };
            httpResponse.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            SetupResponse(mockHandler, httpResponse);
        }

        public static void SetupErrorResponse(this Mock<HttpMessageHandler> mockHandler, HttpStatusCode statusCode)
        {
            var httpResponse = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(string.Empty)
            };

            SetupResponse(mockHandler, httpResponse);
        }

        public static void SetupResponse(this Mock<HttpMessageHandler> mockHandler, HttpResponseMessage response)
        {
            mockHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(response);
        }
    }
}
