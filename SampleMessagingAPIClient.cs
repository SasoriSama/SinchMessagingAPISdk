using SinchMessagingAPISdk.Services;

namespace SinchMessagingAPISdk
{
    public class SampleMessagingAPIClient(IContactService contacts, IMessageService messages)
    {
        /// <summary>
        /// Provides access to contact-related operations.
        /// </summary>
        public IContactService Contacts { get; } = contacts;


        /// <summary>
        /// Provides access to message-related operations.
        /// </summary>
        public IMessageService Messages { get; } = messages;
    }
}
