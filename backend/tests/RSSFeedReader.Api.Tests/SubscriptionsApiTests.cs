using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Controllers;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Tests;

public sealed class SubscriptionsApiTests
{
    [Fact]
    public void GetSubscriptions_ReturnsEmptyList()
    {
        var controller = new SubscriptionsController(new SubscriptionService());

        var response = controller.GetSubscriptions();

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        var subscriptions = Assert.IsAssignableFrom<IReadOnlyCollection<RSSFeedReader.Api.Models.Subscription>>(ok.Value);
        Assert.Empty(subscriptions);
    }

    [Fact]
    public void PostSubscription_ReturnsCreatedAndPreventsDuplicate()
    {
        var controller = new SubscriptionsController(new SubscriptionService());
        var first = controller.AddSubscription(new AddSubscriptionRequest
        {
            Url = "https://example.com/feed.xml"
        });
        var duplicate = controller.AddSubscription(new AddSubscriptionRequest
        {
            Url = "https://example.com/feed.xml"
        });

        Assert.Equal(StatusCodes.Status201Created,
            Assert.IsType<ObjectResult>(first.Result).StatusCode);
        Assert.Equal(StatusCodes.Status409Conflict,
            Assert.IsType<ConflictObjectResult>(duplicate.Result).StatusCode);
    }
}
