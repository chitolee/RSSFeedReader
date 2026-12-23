using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Controllers;

[ApiController]
[Route("api/subscriptions")]
public sealed class SubscriptionsController(SubscriptionService subscriptionService) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyCollection<Subscription>> GetSubscriptions()
    {
        return Ok(subscriptionService.GetAll());
    }

    [HttpPost]
    public ActionResult<Subscription> AddSubscription([FromBody] AddSubscriptionRequest request)
    {
        var trimmedUrl = request.Url?.Trim();
        var result = subscriptionService.Add(trimmedUrl);
        return result switch
        {
            SubscriptionAddResult.Blank => BadRequest(new { message = "A URL is required." }),
            SubscriptionAddResult.Duplicate => Conflict(new { message = "This subscription is already in the list." }),
            SubscriptionAddResult.Added => StatusCode(StatusCodes.Status201Created,
                new Subscription { Url = trimmedUrl! }),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}

public sealed class AddSubscriptionRequest
{
    public string? Url { get; init; }
}
