using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SinchMessagingAPISdk.Core;
using SinchMessagingAPISdk.Services;
using System.Net.Http.Headers;

namespace SinchMessagingAPISdk.Extensions
{
    /// <summary>
    /// Extension methods to register the Sample Messaging API client in the dependency injection container.
    /// </summary>
    public static class SampleMessagingApiServiceCollectionExtensions
    {
        /// <summary>
        /// Registers the <see cref="SampleMessagingAPIClient"/> and related services with the dependency injection container.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
        /// <param name="configure">An action to configure <see cref="MessagingApiOptions"/> with a BaseUrl and an ApiKey.</param>
        /// <returns>The updated <see cref="IServiceCollection"/>.</returns>
        public static IServiceCollection AddSampleMessagingApiClient(this IServiceCollection services, Action<MessagingApiOptions> configure)
        {
            services.AddOptions<MessagingApiOptions>()
                .Configure(configure)
                .ValidateDataAnnotations()
                .Validate(options =>
                        Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _),
                        "BaseUrl must be a valid absolute URI"
                    );
            services.AddHttpClient<SampleMessagingAPIClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<MessagingApiOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);
            });

            services.AddSingleton<IHttpResponseHandler, HttpResponseHandler>();
            services.AddTransient<IContactService>(sp => CreateService(sp, (client, handler) => new ContactService(client, handler)));
            services.AddTransient<IMessageService>(sp => CreateService(sp, (client, handler) => new MessageService(client, handler)));
            services.AddTransient<SampleMessagingAPIClient>();
            return services;
        }

        private static TService CreateService<TService>(IServiceProvider sp, Func<HttpClient, IHttpResponseHandler, TService> factory)
        {
            var clientFactory = sp.GetRequiredService<IHttpClientFactory>();
            var client = clientFactory.CreateClient("SampleMessagingAPIClient");
            var handler = sp.GetRequiredService<IHttpResponseHandler>();
            return factory(client, handler);
        }
    }
}
