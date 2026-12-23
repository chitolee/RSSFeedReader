using System.Net.Http.Json;

namespace RSSFeedReader.UI.Services;

public sealed class SubscriptionApiService(HttpClient httpClient)
{
    public async Task<IReadOnlyList<SubscriptionModel>> GetSubscriptionsAsync()
    {
        return await httpClient.GetFromJsonAsync<List<SubscriptionModel>>("subscriptions")
            ?? [];
    }

    public async Task<SubscriptionOperationResult> AddSubscriptionAsync(string url)
    {
        using var response = await httpClient.PostAsJsonAsync("subscriptions", new { url });
        if (response.IsSuccessStatusCode)
        {
            return SubscriptionOperationResult.Success;
        }

        if ((int)response.StatusCode == 409)
        {
            return SubscriptionOperationResult.Duplicate;
        }

        return SubscriptionOperationResult.Invalid;
    }
}

public sealed class SubscriptionModel
{
    public string Url { get; set; } = string.Empty;
}

public enum SubscriptionOperationResult
{
    Success,
    Invalid,
    Duplicate
}
