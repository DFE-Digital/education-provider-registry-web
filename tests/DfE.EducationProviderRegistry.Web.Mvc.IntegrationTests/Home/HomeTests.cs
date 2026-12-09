using DfE.Document.Abstractions;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Home;

public sealed class HomeTests
{
    [Fact]
    public async Task HomePage_Returns_Success()
    {
        // Arrange
        using WebApplicationFactory<Program> factory = new();
        using HttpClient client = factory.CreateClient();

        // Act
        using HttpResponseMessage httpResponseMessage = await client.GetAsync("/", TestContext.Current.CancellationToken);

        // Assert
        IHtmlDocument document = await httpResponseMessage.AssertSuccessfulHtmlResponseAsync();

        IQueryHandler queryHandler =
            new QueryHandler(
                SearchContext.From(document));

        HomePage page = new(queryHandler);

        // TODO expand to links on home
        Assert.Equal("Find education provider information", page.Heading());
    }
}
