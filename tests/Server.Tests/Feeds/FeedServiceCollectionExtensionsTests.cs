using System.Net;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Paperwire.Server.Feeds;

namespace Paperwire.Server.Tests.Feeds;

public sealed class FeedServiceCollectionExtensionsTests
{
    private const string MinimalRss = """
        <?xml version="1.0" encoding="utf-8"?>
        <rss version="2.0"><channel><title>Test</title><link>https://example.com/</link><description>Test</description></channel></rss>
        """;

    private sealed class CapturingHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        public List<string> UserAgents { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            UserAgents.Add(request.Headers.UserAgent.ToString());
            return Task.FromResult(responder(request));
        }
    }

    private static (ServiceProvider Provider, CapturingHandler FeedHandler, CapturingHandler FaviconHandler) BuildServices(string? userAgent)
    {
        var feedHandler = new CapturingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(MinimalRss, Encoding.UTF8, "application/rss+xml"),
        });
        var faviconHandler = new CapturingHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));

        var configValues = new Dictionary<string, string?>();
        if (userAgent is not null)
        {
            configValues["Feeds:UserAgent"] = userAgent;
        }

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configValues)
            .Build();

        var services = new ServiceCollection();
        services.AddFeeds(configuration, new PaperwireCoreOptions
        {
            ConfigureFeedFetcherHttpClient = builder => builder.ConfigurePrimaryHttpMessageHandler(() => feedHandler),
            ConfigureFaviconHttpClient = builder => builder.ConfigurePrimaryHttpMessageHandler(() => faviconHandler),
        });

        return (services.BuildServiceProvider(), feedHandler, faviconHandler);
    }

    [Fact]
    public async Task AddFeeds_UsesPaperwireDefaultUserAgent_WhenUnconfigured()
    {
        var (provider, feedHandler, faviconHandler) = BuildServices(userAgent: null);
        await using var _ = provider;

        var fetcher = provider.GetRequiredService<IFeedFetcher>();
        var favicons = provider.GetRequiredService<IFaviconService>();

        await fetcher.FetchAsync(new Uri("https://example.com/feed.xml"), default);
        await favicons.GetAsync(new Uri("https://example.com/feed.xml"), default);

        feedHandler.UserAgents.Should().NotBeEmpty().And.AllBe("Paperwire/1.0");
        faviconHandler.UserAgents.Should().NotBeEmpty().And.AllBe("Paperwire/1.0");
    }

    [Fact]
    public async Task AddFeeds_UsesConfiguredUserAgent_WhenFeedsUserAgentIsSet()
    {
        var (provider, feedHandler, faviconHandler) = BuildServices(userAgent: "CustomHost/2.0");
        await using var _ = provider;

        var fetcher = provider.GetRequiredService<IFeedFetcher>();
        var favicons = provider.GetRequiredService<IFaviconService>();

        await fetcher.FetchAsync(new Uri("https://example.com/feed.xml"), default);
        await favicons.GetAsync(new Uri("https://example.com/feed.xml"), default);

        feedHandler.UserAgents.Should().NotBeEmpty().And.AllBe("CustomHost/2.0");
        faviconHandler.UserAgents.Should().NotBeEmpty().And.AllBe("CustomHost/2.0");
    }

    [Fact]
    public async Task AddFeeds_FallsBackToDefaultUserAgent_WhenFeedsUserAgentIsWhitespace()
    {
        var (provider, feedHandler, faviconHandler) = BuildServices(userAgent: "   ");
        await using var _ = provider;

        var fetcher = provider.GetRequiredService<IFeedFetcher>();
        var favicons = provider.GetRequiredService<IFaviconService>();

        await fetcher.FetchAsync(new Uri("https://example.com/feed.xml"), default);
        await favicons.GetAsync(new Uri("https://example.com/feed.xml"), default);

        feedHandler.UserAgents.Should().NotBeEmpty().And.AllBe("Paperwire/1.0");
        faviconHandler.UserAgents.Should().NotBeEmpty().And.AllBe("Paperwire/1.0");
    }
}
