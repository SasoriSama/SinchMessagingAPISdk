using System.Text.Json.Serialization;

namespace SinchMessagingAPISdk.Models
{
    public class Contact
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = default!;

        [JsonPropertyName("phone")]
        public string Phone { get; set; } = default!;
    }
}
