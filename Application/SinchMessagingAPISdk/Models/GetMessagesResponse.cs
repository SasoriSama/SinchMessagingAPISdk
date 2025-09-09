using System.Text.Json.Serialization;

namespace SinchMessagingAPISdk.Models
{
    public class GetMessagesResponse
    {
        [JsonPropertyName("messages")]
        public List<Message> Messages { get; set; } = [];

        [JsonPropertyName("data")]
        public MessageResponseData Data { get; set; } = new();

        [JsonPropertyName("page")]
        public int Page { get; set; }

        [JsonPropertyName("quantityPerPage")]
        public int QuantityPerPage { get; set; }
    }

    public class MessageResponseData
    {
        [JsonPropertyName("contacts")]
        public Dictionary<string, Contact> Contacts { get; set; } = [];
    }
}
