using System.Net;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Health;

public sealed class HealthTests
{
    [Fact]
    public async Task Health_ReturnsSuccess()
    {
        // Arrange
        using WebApplicationFactory<Program> factory = new();
        using HttpClient client = factory.CreateClient();

        // Act
        using HttpResponseMessage httpResponseMessage = await client.GetAsync("/health", TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, httpResponseMessage.StatusCode);
    }
}
