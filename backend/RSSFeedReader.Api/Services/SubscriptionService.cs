using System.Collections.Concurrent;
using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class SubscriptionService
{
    private readonly ConcurrentDictionary<string, Subscription> subscriptions = new(StringComparer.Ordinal);

    public IReadOnlyCollection<Subscription> GetAll()
    {
        return subscriptions.Values
            .OrderBy(subscription => subscription.Url, StringComparer.Ordinal)
            .ToArray();
    }

    public SubscriptionAddResult Add(string? url)
    {
        var trimmedUrl = url?.Trim();
        if (string.IsNullOrWhiteSpace(trimmedUrl))
        {
            return SubscriptionAddResult.Blank;
        }

        var subscription = new Subscription { Url = trimmedUrl };
        if (!subscriptions.TryAdd(trimmedUrl, subscription))
        {
            return SubscriptionAddResult.Duplicate;
        }

        return SubscriptionAddResult.Added;
    }
}

public enum SubscriptionAddResult
{
    Added,
    Blank,
    Duplicate
}
