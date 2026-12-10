using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.EstablishmentDetails;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Shared;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages.Establishments;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details;

public sealed class EstablishmentAddressDisplayTests
{
    [Fact]
    public async Task Address_Is_Displayed()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithAddressLine1("1 Test Street")
                .WithAddressLine2("Test Area")
                .WithTown("Test Town")
                .WithCounty("Test County")
                .WithPostcode("TE1 1ST")
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent? displayedAddress = page.Address();
        Assert.NotNull(displayedAddress);
        Assert.Contains("1 Test Street", displayedAddress.Text);
        Assert.Contains("Test Area", displayedAddress.Text);
        Assert.Contains("Test Town", displayedAddress.Text);
        Assert.Contains("Test County", displayedAddress.Text);
        Assert.Contains("TE1 1ST", displayedAddress.Text);
    }
}
