using DfE.Document.Abstractions;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Help;

public sealed class HelpTests
{
    [Fact]
    public async Task HelpPage_Returns_Success()
    {
        // Arrange
        using WebApplicationFactory<Program> factory = new();
        using HttpClient client = factory.CreateClient();

        // Act
        using HttpResponseMessage httpResponseMessage = await client.GetAsync("/help", TestContext.Current.CancellationToken);

        // Assert
        IHtmlDocument document = await httpResponseMessage.AssertSuccessfulHtmlResponseAsync();

        IQueryHandler queryHandler =
            new QueryHandler(
                SearchContext.From(document));

        HelpPage page = new(queryHandler);

        Assert.Equal("Help using Find education provider records", page.Heading());
    }
}
