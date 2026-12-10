using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.EstablishmentDetails;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages.Establishments;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details;

public sealed class EstablishmentSenProvisionsDisplayTests
{
    [Fact]
    public async Task Sen_Provisions_Are_Displayed()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithSenProvision("Has SEN provision")
                .WithSenProvisions(
                [
                    "Autistic spectrum disorder",
                    "Speech, language and communication needs"
                ])
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent? senProvisions = page.SenProvisions();
        Assert.NotNull(senProvisions);
        Assert.Contains("Autistic spectrum disorder", senProvisions.Text);
        Assert.Contains("Speech, language and communication needs", senProvisions.Text);
    }
}
