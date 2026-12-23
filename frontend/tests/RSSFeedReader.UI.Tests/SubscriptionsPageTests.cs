using Bunit;
using Microsoft.Extensions.DependencyInjection;
using RSSFeedReader.UI.Pages;
using RSSFeedReader.UI.Services;

namespace RSSFeedReader.UI.Tests;

public sealed class SubscriptionsPageTests : BunitContext
{
    [Fact]
    public void Page_RendersEmptyState()
    {
        var httpClient = new HttpClient(new StubHandler())
        {
            BaseAddress = new Uri("http://localhost:5151/api/")
        };
        Services.AddSingleton(httpClient);
        Services.AddScoped<SubscriptionApiService>();

        var cut = Render<Subscriptions>();

        Assert.Contains("No subscriptions yet.", cut.Markup);
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var content = request.Method == HttpMethod.Post
                ? "[{\"url\":\"https://example.com/feed.xml\"}]"
                : "[]";
            return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(content, System.Text.Encoding.UTF8, "application/json")
            });
        }
    }
}
