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
    public class ContactServiceTests : TestBase
    {
        private ContactService _contactService = null!;

        [TestInitialize]
        public void Setup()
        {
            _contactService = new ContactService(HttpClient, ResponseHandlerMock.Object);
        }

        [TestMethod]
        public async Task CreateContactAsync_WhenValidRequest_ShouldReturnCreatedContact()
        {
            // Arrange
            var request = Fixture.Create<ContactRequest>();
            var expectedContact = Fixture.Create<Contact>();

            HttpHandlerMock.SetupJsonResponse(expectedContact);
            ResponseHandlerMock.Setup(h => h.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>()))
                               .Returns(Task.CompletedTask);

            // Act
            var result = await _contactService.CreateContactAsync(request);

            // Assert
            result.Should().BeEquivalentTo(expectedContact);
        }

        [TestMethod]
        public async Task CreateContactAsync_WhenApiReturnsError_ShouldThrowException()
        {
            // Arrange
            HttpHandlerMock.SetupErrorResponse(HttpStatusCode.BadRequest);
            ResponseHandlerMock.Setup(h => h.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>()))
                               .ThrowsAsync(new HttpRequestException("Bad Request"));

            // Act & Assert
            await Assert.ThrowsExceptionAsync<HttpRequestException>(() =>
                _contactService.CreateContactAsync(Fixture.Create<ContactRequest>()));
        }

        [TestMethod]
        public async Task ListContactsAsync_WhenCalled_ShouldReturnContactsList()
        {
            // Arrange
            var response = Fixture.Create<ListContactsResponse>();
            HttpHandlerMock.SetupJsonResponse(response);
            ResponseHandlerMock.Setup(h => h.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>()))
                               .Returns(Task.CompletedTask);

            // Act
            var result = await _contactService.ListContactsAsync();

            // Assert
            result.Should().BeEquivalentTo(response);
        }

        [TestMethod]
        public async Task GetContactAsync_WhenContactExists_ShouldReturnContact()
        {
            // Arrange
            var contact = Fixture.Create<Contact>();
            HttpHandlerMock.SetupJsonResponse(contact);
            ResponseHandlerMock.Setup(h => h.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>()))
                               .Returns(Task.CompletedTask);

            // Act
            var result = await _contactService.GetContactAsync(contact.Id!);

            // Assert
            result.Should().BeEquivalentTo(contact);
        }

        [TestMethod]
        public async Task GetContactAsync_WhenContactNotFound_ShouldThrow()
        {
            // Arrange
            HttpHandlerMock.SetupErrorResponse(HttpStatusCode.NotFound);
            ResponseHandlerMock.Setup(h => h.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>()))
                               .ThrowsAsync(new HttpRequestException("Not Found"));

            // Act & Assert
            await Assert.ThrowsExceptionAsync<HttpRequestException>(() =>
                _contactService.GetContactAsync("non-existent-id"));
        }

        [TestMethod]
        public async Task UpdateContactAsync_WhenValidRequest_ShouldReturnUpdatedContact()
        {
            // Arrange
            var updatedContact = Fixture.Create<Contact>();
            HttpHandlerMock.SetupJsonResponse(updatedContact);
            ResponseHandlerMock.Setup(h => h.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>()))
                               .Returns(Task.CompletedTask);

            // Act
            var result = await _contactService.UpdateContactAsync(updatedContact.Id!, Fixture.Create<ContactRequest>());

            // Assert
            result.Should().BeEquivalentTo(updatedContact);
        }

        [TestMethod]
        public async Task DeleteContactAsync_WhenContactExists_ShouldCompleteWithoutError()
        {
            // Arrange
            HttpHandlerMock.SetupResponse(new HttpResponseMessage(HttpStatusCode.NoContent));
            ResponseHandlerMock.Setup(h => h.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>()))
                               .Returns(Task.CompletedTask);

            // Act
            var act = () => _contactService.DeleteContactAsync("some-id");

            // Assert
            await act.Should().NotThrowAsync();
        }

        [TestMethod]
        public async Task DeleteContactAsync_WhenContactDoesNotExist_ShouldThrow()
        {
            // Arrange
            HttpHandlerMock.SetupErrorResponse(HttpStatusCode.NotFound);
            ResponseHandlerMock.Setup(h => h.EnsureSuccessOrThrowAsync(It.IsAny<HttpResponseMessage>()))
                               .ThrowsAsync(new HttpRequestException("Not Found"));

            // Act & Assert
            await Assert.ThrowsExceptionAsync<HttpRequestException>(() =>
                _contactService.DeleteContactAsync("non-existent-id"));
        }
    }
}
