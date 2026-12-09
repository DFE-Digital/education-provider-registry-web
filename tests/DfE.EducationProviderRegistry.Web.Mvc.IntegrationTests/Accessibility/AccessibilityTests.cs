using DfE.Document.Abstractions;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Accessibility;

public sealed class AccessibilityTests
{
    [Fact]
    public async Task AccessibilityPage_ReturnsSuccess()
    {
        // Arrange
        using WebApplicationFactory<Program> factory = new();

        using HttpClient client = factory.CreateClient();

        // Act
        using HttpResponseMessage httpResponseMessage = await client.GetAsync("/accessibility", TestContext.Current.CancellationToken);

        // Assert
        IHtmlDocument document = await httpResponseMessage.AssertSuccessfulHtmlResponseAsync();

        IQueryHandler queryHandler =
            new QueryHandler(
                SearchContext.From(document));

        AccessibilityPage page = new(queryHandler);

        Assert.Equal("Accessibility", page.Heading());
    }
}
