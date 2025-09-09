using SinchMessagingAPISdk.Core;
using SinchMessagingAPISdk.Models;
using System.Net.Http.Json;

namespace SinchMessagingAPISdk.Services
{
    internal class MessageService(HttpClient httpClient, IHttpResponseHandler httpResponseHandler)
        : ApiClientBase(httpClient, httpResponseHandler), IMessageService
    {
        public async Task<Message?> SendMessageAsync(CreateMessageRequest request) =>
            await SendAsync<Message>(() => _httpClient.PostAsJsonAsync("/messages", request));

        public async Task<Message?> GetMessageByIdAsync(string id) =>
            await SendAsync<Message>(() => _httpClient.GetAsync($"/messages/{id}"));

        public async Task<GetMessagesResponse?> ListMessagesAsync(int page = 1, int limit = 100) =>
            await SendAsync<GetMessagesResponse>(() => _httpClient.GetAsync($"/messages?page={page}&limit={limit}"));
    }
}
