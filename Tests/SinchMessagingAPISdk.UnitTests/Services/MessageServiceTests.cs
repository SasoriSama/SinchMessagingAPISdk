using AutoFixture;
using FluentAssertions;
using Moq;
using SinchMessagingAPISdk.Models;
using SinchMessagingAPISdk.Services;
using SinchMessagingAPISdk.UnitTests.Utils;
using System.Net;

namespace SinchMessagingAPISdk.UnitTests.Services
{
    [TestClass]
    public class MessageServiceTests : TestBase
    {
        private MessageService _messageService = null!;

        [TestInitialize]
        public void Setup()
        {
            _messageService = new MessageService(HttpClient, ResponseHandlerMock.Object);
        }

        [TestMethod]
        public async Task SendMessageAsync_WhenValidRequest_ShouldReturnMessage()
        {
            // Arrange
            var request = Fixture.Create<CreateMessageRequest>();
            var expectedResponse = Fixture.Create<Message>();
            HttpHandlerMock.SetupJsonResponse(expectedResponse);
            ResponseHandlerMock.Setup(x => x.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>())).Returns(Task.CompletedTask);

            // Act
            var result = await _messageService.SendMessageAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);
        }

        [TestMethod]
        public async Task SendMessageAsync_WhenServerError_ShouldThrowException()
        {
            // Arrange
            var request = Fixture.Create<CreateMessageRequest>();
            HttpHandlerMock.SetupErrorResponse(HttpStatusCode.InternalServerError);
            ResponseHandlerMock.Setup(x => x.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>()))
                .ThrowsAsync(new HttpRequestException("Server error"));

            // Act & Assert
            await Assert.ThrowsExceptionAsync<HttpRequestException>(() => _messageService.SendMessageAsync(request));
        }

        [TestMethod]
        public async Task GetMessageByIdAsync_WhenMessageExists_ShouldReturnMessage()
        {
            // Arrange
            var messageId = Fixture.Create<string>();
            var expectedMessage = Fixture.Create<Message>();
            HttpHandlerMock.SetupJsonResponse(expectedMessage);
            ResponseHandlerMock.Setup(x => x.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>())).Returns(Task.CompletedTask);

            // Act
            var result = await _messageService.GetMessageByIdAsync(messageId);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedMessage);
        }

        [TestMethod]
        public async Task GetMessageByIdAsync_WhenNotFound_ShouldThrowException()
        {
            // Arrange
            var messageId = Fixture.Create<string>();
            HttpHandlerMock.SetupErrorResponse(HttpStatusCode.NotFound);
            ResponseHandlerMock.Setup(x => x.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>()))
                .ThrowsAsync(new HttpRequestException("Not found"));

            // Act & Assert
            await Assert.ThrowsExceptionAsync<HttpRequestException>(() => _messageService.GetMessageByIdAsync(messageId));
        }

        [TestMethod]
        public async Task ListMessagesAsync_WhenMessagesExist_ShouldReturnList()
        {
            // Arrange
            var expectedResponse = Fixture.Create<GetMessagesResponse>();
            HttpHandlerMock.SetupJsonResponse(expectedResponse);
            ResponseHandlerMock.Setup(x => x.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>())).Returns(Task.CompletedTask);

            // Act
            var result = await _messageService.ListMessagesAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedResponse);
        }

        [TestMethod]
        public async Task ListMessagesAsync_WhenServerError_ShouldThrowException()
        {
            // Arrange
            HttpHandlerMock.SetupErrorResponse(HttpStatusCode.InternalServerError);
            ResponseHandlerMock.Setup(x => x.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>()))
                .ThrowsAsync(new HttpRequestException("Server error"));

            // Act & Assert
            await Assert.ThrowsExceptionAsync<HttpRequestException>(() => _messageService.ListMessagesAsync());
        }
    }
}
