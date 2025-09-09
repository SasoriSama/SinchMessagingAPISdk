using FluentAssertions;
using SinchMessagingAPISdk.Core;
using SinchMessagingAPISdk.Exceptions;
using System.Net;

namespace SinchMessagingAPISdk.UnitTests.Core
{
    [TestClass]
    public class HttpResponseHandlerTests
    {
        private HttpResponseHandler _handler = null!;

        [TestInitialize]
        public void Setup()
        {
            _handler = new HttpResponseHandler();
        }

        [TestMethod]
        public async Task EnsureSuccessOrThrowAsync_WhenStatusIsSuccess_ShouldNotThrow()
        {
            // Arrange
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("")
            };

            // Act & Assert
            await _handler.Invoking(h => h.EnsureSuccessOrThrowAsync(response)).Should().NotThrowAsync();
        }

        [TestMethod]
        public async Task EnsureSuccessOrThrowAsync_WhenBadRequest_ShouldThrowApiExceptionWithContent()
        {
            // Arrange
            var content = "Invalid input";
            var response = new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent(content)
            };

            // Act
            Func<Task> act = () => _handler.EnsureSuccessOrThrowAsync(response);

            // Assert
            var ex = await act.Should().ThrowAsync<ApiException>();
            ex.Which.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            ex.Which.Message.Should().Contain("Bad Request");
            ex.Which.ResponseContent.Should().Be(content);
        }

        [TestMethod]
        public async Task EnsureSuccessOrThrowAsync_WhenInternalServerError_ShouldThrowGenericServerError()
        {
            // Arrange
            var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("")
            };

            // Act
            Func<Task> act = () => _handler.EnsureSuccessOrThrowAsync(response);

            // Assert
            var ex = await act.Should().ThrowAsync<ApiException>();
            ex.Which.Message.Should().Be("Server error occurred.");
        }

        [TestMethod]
        public async Task EnsureSuccessOrThrowAsync_WhenUnexpectedStatus_ShouldIncludeStatusCodeAndContent()
        {
            // Arrange
            var content = "Some error";
            var response = new HttpResponseMessage((HttpStatusCode)418) // I'm a teapot
            {
                Content = new StringContent(content)
            };

            // Act
            Func<Task> act = () => _handler.EnsureSuccessOrThrowAsync(response);

            // Assert
            var ex = await act.Should().ThrowAsync<ApiException>();
            ex.Which.Message.Should().Contain("418").And.Contain(content);
        }
    }
}
