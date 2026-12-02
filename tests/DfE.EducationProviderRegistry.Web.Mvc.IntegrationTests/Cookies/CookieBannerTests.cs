using System.Net;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;
using DfE.EducationProviderRegistry.Web.SharedTests.Features.Cookies;
using Microsoft.AspNetCore.TestHost;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Cookies;

public sealed class CookieBannerTests
{
    [Theory]
    [InlineData("/")]
    [InlineData("/cookies")]
    [InlineData("/search")]
    public async Task GET_Any_Route_Displays_Cookie_Banner(string path)
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;
        using WebApplicationFactory<Program> factory = new();
        using HttpClient client = factory.CreateClient();

        // Act
        using HttpResponseMessage response = await client.GetAsync(path, ct);

        // Assert
        using IHtmlDocument doc = await response.AssertSuccessfulHtmlResponseAsync();

        CookieBannerComponent banner = new(SearchContext.From(doc));
        Assert.True(banner.Exists());
    }

    [Theory]
    [InlineData("/", true)]
    [InlineData("/cookies", true)]
    [InlineData("/cookies", false)]
    [InlineData("/search", false)]
    public async Task GET_Any_Route_With_Analytics_Cookie_Does_Not_Display_Cookie_Banner(string path, bool enableAnalytics)
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;
        using WebApplicationFactory<Program> factory = new();
        using HttpClient client = factory.CreateClient();

        HttpRequestMessage request = new(HttpMethod.Get, path);

        request.Headers.Add
            ("Cookie", CookieFactory.AnalyticsCookie(client.BaseAddress!, enableAnalytics).ToString());

        // Act
        using HttpResponseMessage response = await client.SendAsync(request, ct);

        // Assert
        using IHtmlDocument doc = await response.AssertSuccessfulHtmlResponseAsync();
        CookieBannerComponent banner = new(SearchContext.From(doc));
        Assert.False(banner.Exists());
    }

    [Theory]
    [InlineData("/", false)]
    [InlineData("/search", true)]
    public async Task POST_Cookie_Banner_Redirects_Back_To_Current_Route(string path, bool analytics)
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;

        using WebApplicationFactory<Program> factory = CreateWebApplicationFactory();

        using HttpClient client = factory.CreateClient();

        AntiForgeryContext antiForgery = await client.GetAntiforgeryTokensAsync(ct);

        using HttpResponseMessage initialResponse = await client.GetAsync(path, ct);

        using IHtmlDocument initialDocument =
            await initialResponse.AssertSuccessfulHtmlResponseAsync();

        CookieBannerComponent banner =
            new(SearchContext.From(initialDocument));

        HtmlForm form =
            banner
                .GetForm(analytics)
                .AddField(antiForgery.FormFieldName, antiForgery.RequestToken);

        HttpRequestMessage request = form.ToHttpRequestMessage();
        request.Headers.Add("Cookie", antiForgery.CookieHeader);

        // Act
        using HttpResponseMessage response = await client.SendAsync(request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(path, response.Headers.Location?.OriginalString);
    }

    private static WebApplicationFactory<Program> CreateWebApplicationFactory()
    {
        WebApplicationFactory<Program> factory =
            new WebApplicationFactory<Program>()
                .WithWebHostBuilder((builder) =>
                    builder.ConfigureTestServices((services)
                        => services.AddTestAntiForgeryTokenServices()));

        // Must be set else Secure Cookies are not sent
        factory.ClientOptions.BaseAddress = new("https://localhost");
        factory.ClientOptions.AllowAutoRedirect = false;

        return factory;
    }
}
