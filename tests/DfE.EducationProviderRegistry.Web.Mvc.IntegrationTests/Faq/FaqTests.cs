using DfE.Document.Abstractions;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Faq;

public sealed class FaqTests
{
    [Fact]
    public async Task FaqPage_ReturnsSuccess()
    {
        // Arrange
        using WebApplicationFactory<Program> factory = new();

        using HttpClient client = factory.CreateClient();
        // Act

        using HttpResponseMessage httpResponseMessage = await client.GetAsync("/faq", TestContext.Current.CancellationToken);

        // Assert
        IHtmlDocument document = await httpResponseMessage.AssertSuccessfulHtmlResponseAsync();

        IQueryHandler queryHandler =
            new QueryHandler(
                SearchContext.From(document));

        FaqPage page = new(queryHandler);

        Assert.Equal("Frequently asked questions (FAQs)", page.Heading());
    }
}
