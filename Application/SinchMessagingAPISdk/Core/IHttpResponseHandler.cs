namespace SinchMessagingAPISdk.Core
{
    public interface IHttpResponseHandler
    {
        Task EnsureSuccessOrThrowAsync(HttpResponseMessage response);
    }
}
