using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Tests;

public sealed class SubscriptionServiceTests
{
    [Fact]
    public void Add_TrimsAndAddsUniqueSubscription()
    {
        var service = new SubscriptionService();

        var result = service.Add("  https://example.com/feed.xml  ");

        Assert.Equal(SubscriptionAddResult.Added, result);
        Assert.Equal("https://example.com/feed.xml",
            Assert.Single(service.GetAll()).Url);
    }

    [Fact]
    public void Add_RejectsBlankAndDuplicateUrls()
    {
        var service = new SubscriptionService();

        Assert.Equal(SubscriptionAddResult.Blank, service.Add("   "));
        Assert.Equal(SubscriptionAddResult.Added, service.Add("https://example.com/feed.xml"));
        Assert.Equal(SubscriptionAddResult.Duplicate, service.Add("https://example.com/feed.xml"));
        Assert.Single(service.GetAll());
    }
}
