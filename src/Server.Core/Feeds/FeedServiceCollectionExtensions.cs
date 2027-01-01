using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Paperwire.Server.Feeds;

public static class FeedServiceCollectionExtensions
{
    public const string DefaultUserAgent = "Paperwire/1.0";

    public static IServiceCollection AddFeeds(
        this IServiceCollection services,
        IConfiguration? configuration = null,
        PaperwireCoreOptions? coreOptions = null)
    {
        if (configuration is not null)
        {
            services.Configure<FeedLimitsOptions>(configuration.GetSection(FeedLimitsOptions.SectionName));
            services.Configure<OutboundNetworkOptions>(configuration.GetSection(OutboundNetworkOptions.SectionName));
        }

        var configuredUserAgent = configuration?["Feeds:UserAgent"]?.Trim();
        var userAgent = string.IsNullOrWhiteSpace(configuredUserAgent) ? DefaultUserAgent : configuredUserAgent;

        services.TryAddScoped<IFeedLimitsService, ConfiguredFeedLimitsService>();
        services.AddSingleton<FeedActivationLock>();
        services.AddMemoryCache();

        var faviconClient = services.AddHttpClient<IFaviconService, FaviconService>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(10);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(userAgent);
        }).ConfigurePrimaryHttpMessageHandler(sp =>
            OutboundNetworkPolicy.CreateHandler(sp.GetRequiredService<IOptions<OutboundNetworkOptions>>().Value));

        var feedClient = services.AddHttpClient<IFeedFetcher, FeedFetcher>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(20);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(userAgent);
        }).ConfigurePrimaryHttpMessageHandler(sp =>
            OutboundNetworkPolicy.CreateHandler(sp.GetRequiredService<IOptions<OutboundNetworkOptions>>().Value));

        coreOptions?.ConfigureFaviconHttpClient?.Invoke(faviconClient);
        coreOptions?.ConfigureFeedFetcherHttpClient?.Invoke(feedClient);
        return services;
    }
}
