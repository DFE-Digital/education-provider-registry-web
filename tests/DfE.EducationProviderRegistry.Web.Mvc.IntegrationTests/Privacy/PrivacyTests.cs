using DfE.Document.Abstractions;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Privacy;

public sealed class PrivacyTests
{
    [Fact]
    public async Task PrivacyPage_Returns_Success()
    {
        // Arrange
        using WebApplicationFactory<Program> factory = new();
        using HttpClient client = factory.CreateClient();

        // Act
        using HttpResponseMessage httpResponseMessage = await client.GetAsync("/privacy", TestContext.Current.CancellationToken);

        // Assert
        IHtmlDocument document = await httpResponseMessage.AssertSuccessfulHtmlResponseAsync();

        IQueryHandler queryHandler =
            new QueryHandler(
                SearchContext.From(document));

        PrivacyPage page = new(queryHandler);

        Assert.Equal("Privacy policy", page.Heading());
    }
}
