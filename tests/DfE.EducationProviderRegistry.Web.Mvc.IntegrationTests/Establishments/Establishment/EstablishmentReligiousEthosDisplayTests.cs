using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.EstablishmentDetails;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages.Establishments;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details;

public sealed class EstablishmentReligiousEthosDisplayTests
{
    [Fact]
    public async Task Religious_Ethos_Is_Displayed()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithReligiousEthos("Church of England")
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent? religiousEthos = page.ReligiousEthos();
        Assert.NotNull(religiousEthos);

        Assert.Equal(
            "Church of England",
            religiousEthos.Text);
    }
}
