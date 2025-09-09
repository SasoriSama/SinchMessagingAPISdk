using AutoFixture;
using Moq;
using SinchMessagingAPISdk.Core;

namespace SinchMessagingAPISdk.UnitTests.Utils
{
    [TestClass]
    public abstract class TestBase
    {
        protected IFixture Fixture = new Fixture();
        protected Mock<HttpMessageHandler> HttpHandlerMock = new(MockBehavior.Strict);
        protected Mock<IHttpResponseHandler> ResponseHandlerMock = new(MockBehavior.Strict);
        protected HttpClient HttpClient = null!;

        public TestBase() 
        {
            HttpClient = new HttpClient(HttpHandlerMock.Object)
            {
                BaseAddress = new Uri("https://api.test.com")
            };
        }

        [TestCleanup]
        public void Cleanup()
        {
            HttpHandlerMock.Reset();
            ResponseHandlerMock.Reset();
        }
    }
}
