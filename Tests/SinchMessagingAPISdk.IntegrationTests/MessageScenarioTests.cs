using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using SinchMessagingAPISdk.Models;
using SinchMessagingAPISdk.Extensions;

namespace SinchMessagingAPISdk.IntegrationTests
{
    [TestClass]
    [TestCategory("Integration")]
    public class MessageScenarioTests
    {
        private SampleMessagingAPIClient _client = null!;

        [TestInitialize]
        public void Setup()
        {
            var services = new ServiceCollection();

            services.AddSampleMessagingApiClient(options =>
            {
                options.BaseUrl = "http://localhost:3000";
                options.ApiKey = "there-is-no-key";
            });

            var provider = services.BuildServiceProvider();
            _client = provider.GetRequiredService<SampleMessagingAPIClient>();
        }

        [TestMethod]
        public async Task MessageLifecycleScenario_ShouldBehaveAsExpected()
        {
            // ----------- Step 1: Send a message -----------
            var contactRequest1 = new ContactRequest
            {
                Name = "Alice Doe",
                Phone = "+33600000001"
            };

            var contactRequest2 = new ContactRequest
            {
                Name = "Bob Smith",
                Phone = "+33600000002"
            };
            var contact1 = await _client.Contacts.CreateContactAsync(contactRequest1);
            var contact2 = await _client.Contacts.CreateContactAsync(contactRequest2);

            var request = new CreateMessageRequest
            {
                From = contact1!.Id!,
                Content = "Hello world!",
                To = new ContactID
                {
                    Id = contact2!.Id!
                }
            };

            var sentMessage = await _client.Messages.SendMessageAsync(request);

            sentMessage.Should().NotBeNull();
            sentMessage!.Id.Should().NotBeNullOrEmpty();
            sentMessage.Status.Should().Be("queued");
            sentMessage.Content.Should().Be(request.Content);

            var messageId = sentMessage.Id!;

            // ----------- Step 2: Retrieve message by ID -----------

            var fetchedMessage = await _client.Messages.GetMessageByIdAsync(messageId);

            fetchedMessage.Should().NotBeNull();
            fetchedMessage!.Id.Should().Be(messageId);
            fetchedMessage.Content.Should().Be("Hello world!");

            // ----------- Step 3: List all messages and check presence -----------

            var allMessages = await _client.Messages.ListMessagesAsync();

            allMessages.Should().NotBeNull();
            allMessages!.Messages.Should().Contain(m => m.Id == messageId);

            // ----------- Step 4: Delete both contacts -----------

            await _client.Contacts.DeleteContactAsync(contact1!.Id!);
            await _client.Contacts.DeleteContactAsync(contact2!.Id!);
        }
    }
}
