using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ZohoSubscriptions.Integration.Configuration;
using ZohoSubscriptions.Integration.Interfaces;
using ZohoSubscriptions.Integration.Services;

namespace ZohoSubscriptions.Integration.Configuration;

public static class ZohoServiceExtensions
{
    public static IServiceCollection AddZohoSubscriptions(this IServiceCollection services, Action<ZohoSettings> configure)
    {
        services.Configure(configure);

        services.AddHttpClient<IZohoSubscriptionService, ZohoSubscriptionService>((serviceProvider, client) =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<ZohoSettings>>().Value;
            client.BaseAddress = new Uri(settings.ApiBaseUrl);
            client.DefaultRequestHeaders.Add("X-com-zoho-subscriptions-organizationid", settings.OrganizationId);

            // Note: Authorization header (Bearer token) should be handled by a delegating handler
            // that refreshes the token using ClientId, ClientSecret, and RefreshToken.
            // For brevity, we assume the token is managed or added here.
        });

        return services;
    }
}
