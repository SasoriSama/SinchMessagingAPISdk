using SinchMessagingAPISdk.Models;

namespace SinchMessagingAPISdk.Services
{
    public interface IContactService
    {
        /// <summary>
        /// Create a new contact
        /// </summary>
        /// <param name="request">The contact data to create, with a name and a formatted phone number</param>
        /// <returns>The created <see cref="Contact"/> or null if it failed</returns>
        /// <exception cref="ApiException">Thrown in case of error response</exception>
        Task<Contact?> CreateContactAsync(ContactRequest request);

        /// <summary>
        /// List all existing contacts
        /// </summary>
        /// <param name="pageIndex">The expected page</param>
        /// <param name="max">the max number of contact per pages</param>
        /// <returns>The list of <see cref="Contact"/>, paginated</returns>
        /// <exception cref="ApiException">Thrown in case of error response</exception>
        Task<ListContactsResponse?> ListContactsAsync(int pageIndex = 0, int max = 10);

        /// <summary>
        /// Get a specific contact
        /// </summary>
        /// <param name="contactId">The ID of the expected contact</param>
        /// <returns>The <see cref="Contact"/> if found, null otherwise</returns>
        /// <exception cref="ApiException">Thrown in case of error response</exception>
        Task<Contact?> GetContactAsync(string contactId);

        /// <summary>
        /// Update a contact
        /// </summary>
        /// <param name="contactId">The ID of the contact to update</param>
        /// <param name="request">The new values, with a name and a formatted phone number</param>
        /// <returns>The updated <see cref="Contact"/> or null if it failed</returns>
        /// <exception cref="ApiException">Thrown in case of error response</exception>
        Task<Contact?> UpdateContactAsync(string contactId, ContactRequest request);

        /// <summary>
        /// Delete a contact
        /// </summary>
        /// <param name="contactId">The ID of the contact to delete</param>
        /// <exception cref="ApiException">Thrown in case of error response</exception>
        Task DeleteContactAsync(string contactId);
    }
}
