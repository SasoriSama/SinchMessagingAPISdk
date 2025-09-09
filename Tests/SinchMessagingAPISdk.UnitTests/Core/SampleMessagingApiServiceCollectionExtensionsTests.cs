using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SinchMessagingAPISdk.Core;
using SinchMessagingAPISdk.Services;
using SinchMessagingAPISdk.Extensions;

namespace SinchMessagingAPISdk.UnitTests.Core
{
    [TestClass]
    public class SampleMessagingApiServiceCollectionExtensionsTests
    {
        [TestMethod]
        public void AddSampleMessagingApiClient_ShouldRegisterServicesCorrectly()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSampleMessagingApiClient(opts =>
            {
                opts.BaseUrl = "https://api.example.com";
                opts.ApiKey = "myapikey";
            });

            // Act
            var provider = services.BuildServiceProvider();

            // Assert
            var client = provider.GetService<SampleMessagingAPIClient>();
            client.Should().NotBeNull();

            var contactService = provider.GetService<IContactService>();
            contactService.Should().NotBeNull();

            var messageService = provider.GetService<IMessageService>();
            messageService.Should().NotBeNull();

            var responseHandler = provider.GetService<IHttpResponseHandler>();
            responseHandler.Should().NotBeNull();

            var options = provider.GetService<IOptions<MessagingApiOptions>>()?.Value;
            options.Should().NotBeNull();
            options.BaseUrl.Should().Be("https://api.example.com");
            options.ApiKey.Should().Be("myapikey");
        }

        [TestMethod]
        public void AddSampleMessagingApiClient_WithInvalidBaseUrl_ShouldThrowOptionsValidationException()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSampleMessagingApiClient(opts =>
            {
                opts.BaseUrl = "invalid-url";
                opts.ApiKey = "myapikey";
            });

            // Act
            var provider = services.BuildServiceProvider();

            // Assert
            Action act = () =>
            {
                var options = provider.GetRequiredService<IOptions<MessagingApiOptions>>().Value;
            };

            act.Should().Throw<OptionsValidationException>()
                .WithMessage("*BaseUrl must be a valid absolute URI*");
        }

        [TestMethod]
        public void AddSampleMessagingApiClient_RegistersHttpClientWithCorrectBaseAddressAndAuthHeader()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSampleMessagingApiClient(opts =>
            {
                opts.BaseUrl = "https://api.example.com";
                opts.ApiKey = "myapikey";
            });

            // Act
            var provider = services.BuildServiceProvider();
            var factory = provider.GetRequiredService<IHttpClientFactory>();
            var client = factory.CreateClient(nameof(SampleMessagingAPIClient));

            // Assert
            client.BaseAddress.Should().Be(new Uri("https://api.example.com"));
            client.DefaultRequestHeaders.Authorization.Should().NotBeNull();
            client.DefaultRequestHeaders.Authorization.Scheme.Should().Be("Bearer");
            client.DefaultRequestHeaders.Authorization.Parameter.Should().Be("myapikey");
        }

        [TestMethod]
        public void AddSampleMessagingApiClient_RegistersTransientServices()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSampleMessagingApiClient(opts =>
            {
                opts.BaseUrl = "https://api.example.com";
                opts.ApiKey = "myapikey";
            });
            var provider = services.BuildServiceProvider();

            // Act
            var contactService1 = provider.GetRequiredService<IContactService>();
            var contactService2 = provider.GetRequiredService<IContactService>();
            var messageService1 = provider.GetRequiredService<IMessageService>();
            var messageService2 = provider.GetRequiredService<IMessageService>();

            // Assert
            contactService1.Should().NotBeNull();
            messageService1.Should().NotBeNull();

            // Transient means different instances
            contactService1.Should().NotBeSameAs(contactService2);
            messageService1.Should().NotBeSameAs(messageService2);
        }

        [TestMethod]
        public void AddSampleMessagingApiClient_RegistersSingletonHttpResponseHandler()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSampleMessagingApiClient(opts =>
            {
                opts.BaseUrl = "https://api.example.com";
                opts.ApiKey = "myapikey";
            });
            var provider = services.BuildServiceProvider();

            // Act
            var handler1 = provider.GetRequiredService<IHttpResponseHandler>();
            var handler2 = provider.GetRequiredService<IHttpResponseHandler>();

            // Assert
            handler1.Should().NotBeNull();
            handler1.Should().BeSameAs(handler2);
        }
    }
}
