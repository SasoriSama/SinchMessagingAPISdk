using System.Text.Json.Serialization;

namespace SinchMessagingAPISdk.Models
{
    public class ListContactsResponse
    {
        [JsonPropertyName("contacts")]
        public List<Contact> ContactsList { get; set; } = [];

        [JsonPropertyName("pageNumber")]
        public int PageNumber { get; set; }

        [JsonPropertyName("pageSize")]
        public int PageSize { get; set; }
    }
}
