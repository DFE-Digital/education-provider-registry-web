using DfE.Document.Abstractions;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Glossary;

public sealed class GlossaryTests
{
    [Fact]
    public async Task GlossaryPage_ReturnsSuccess()
    {
        // Arrange
        using WebApplicationFactory<Program> factory = new();

        using HttpClient client = factory.CreateClient();

        // Act
        using HttpResponseMessage httpResponseMessage = await client.GetAsync("/glossary", TestContext.Current.CancellationToken);

        // Assert
        IHtmlDocument document = await httpResponseMessage.AssertSuccessfulHtmlResponseAsync();

        IQueryHandler queryHandler =
            new QueryHandler(
                SearchContext.From(document));

        GlossaryPage page = new(queryHandler);

        Assert.Equal("Glossary of terms", page.Heading());
    }
}
