using System.ComponentModel.DataAnnotations;

namespace SinchMessagingAPISdk.Core
{
    public class MessagingApiOptions
    {
        [Required]
        public string BaseUrl { get; set; } = "http://localhost:3000";


        [Required]
        public string ApiKey { get; set; } = "there-is-no-key";
    }
}
