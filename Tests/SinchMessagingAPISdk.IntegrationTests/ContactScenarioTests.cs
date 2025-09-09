using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using SinchMessagingAPISdk.Models;
using SinchMessagingAPISdk.Extensions;

namespace SinchMessagingAPISdk.IntegrationTests
{
    [TestClass]
    [TestCategory("Integration")]
    public class ContactScenarioTests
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
        public async Task ContactLifecycleScenario_ShouldBehaveAsExpected()
        {
            // ----------- Step 1: Create two contacts -----------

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

            contact1.Should().NotBeNull();
            contact2.Should().NotBeNull();

            contact1!.Name.Should().Be("Alice Doe");
            contact2!.Phone.Should().Be("+33600000002");

            // ----------- Step 2: Retrieve list of contacts -----------

            var contactList = await _client.Contacts.ListContactsAsync();

            contactList.Should().NotBeNull();
            contactList!.ContactsList.Should().HaveCount(2);

            var retrieved2 = contactList.ContactsList.FirstOrDefault(c => c.Id == contact2.Id);
            retrieved2.Should().NotBeNull();

            // ----------- Step 3: Update second contact -----------

            var updatedRequest = new ContactRequest
            {
                Name = "Bob Updated",
                Phone = contact2.Phone // keep same phone
            };

            var updatedContact = await _client.Contacts.UpdateContactAsync(contact2.Id!, updatedRequest);

            updatedContact.Should().NotBeNull();
            updatedContact!.Name.Should().Be("Bob Updated");

            // ----------- Step 4: Get updated contact by ID -----------

            var fetchedUpdatedContact = await _client.Contacts.GetContactAsync(contact2.Id!);
            fetchedUpdatedContact.Should().NotBeNull();
            fetchedUpdatedContact!.Name.Should().Be("Bob Updated");

            // ----------- Step 5: Delete both contacts -----------

            await _client.Contacts.DeleteContactAsync(contact1.Id!);
            await _client.Contacts.DeleteContactAsync(contact2.Id!);

            // ----------- Step 6: Ensure list is empty (or at least doesn't contain the deleted contacts) -----------

            var finalList = await _client.Contacts.ListContactsAsync();

            finalList.Should().NotBeNull();
            finalList!.ContactsList.Should().NotContain(c => c.Id == contact1.Id || c.Id == contact2.Id);
        }
    }
}