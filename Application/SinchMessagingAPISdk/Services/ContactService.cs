using SinchMessagingAPISdk.Core;
using SinchMessagingAPISdk.Models;
using System.Net.Http.Json;

namespace SinchMessagingAPISdk.Services
{
    internal class ContactService(HttpClient httpClient, IHttpResponseHandler httpResponseHandler)
        : ApiClientBase(httpClient, httpResponseHandler), IContactService
    {
        public async Task<Contact?> CreateContactAsync(ContactRequest request) =>
            await SendAsync<Contact>(() => _httpClient.PostAsJsonAsync("/contacts", request));

        public async Task<ListContactsResponse?> ListContactsAsync(int pageIndex = 0, int max = 10)=>
            await SendAsync<ListContactsResponse?>(() => _httpClient.GetAsync($"/contacts?pageIndex={pageIndex}&max={max}"));

        public async Task<Contact?> GetContactAsync(string contactId) =>
            await SendAsync<Contact?>(() => _httpClient.GetAsync($"/contacts/{contactId}"));

        public async Task<Contact?> UpdateContactAsync(string contactId, ContactRequest request) =>
            await SendAsync<Contact?>(() => _httpClient.PatchAsJsonAsync($"/contacts/{contactId}", request));

        public async Task DeleteContactAsync(string contactId) =>
            await SendAsync(() => _httpClient.DeleteAsync($"/contacts/{contactId}"));
    }
}
