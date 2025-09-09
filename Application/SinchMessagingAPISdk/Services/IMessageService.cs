using SinchMessagingAPISdk.Models;

namespace SinchMessagingAPISdk.Services
{
    public interface IMessageService
    {
        /// <summary>
        /// Sends a new message.
        /// </summary>
        /// <param name="request">The message request containing content and recipient info.</param>
        /// <returns>The created message if successful.</returns>
        Task<Message?> SendMessageAsync(CreateMessageRequest request);

        /// <summary>
        /// Retrieves a message by its ID.
        /// </summary>
        /// <param name="id">The ID of the message to retrieve.</param>
        /// <returns>The message if found, or null otherwise.</returns>
        Task<Message?> GetMessageByIdAsync(string id);

        /// <summary>
        /// Retrieves a paginated list of messages.
        /// </summary>
        /// <param name="page">Page number to retrieve.</param>
        /// <param name="limit">Number of items per page.</param>
        /// <returns>A list of messages with metadata.</returns>
        Task<GetMessagesResponse?> ListMessagesAsync(int page = 1, int limit = 100);
    }
}
