using System.Text.Json.Serialization;

namespace SinchMessagingAPISdk.Models
{
    public class CreateMessageRequest
    {
        [JsonPropertyName("from")]
        public string From { get; set; } = default!;

        [JsonPropertyName("to")]
        public ContactID To { get; set; } = default!;

        [JsonPropertyName("content")]
        public string Content { get; set; } = default!;
    }

    public class ContactID
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = default!;
    }
}
