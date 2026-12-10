using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.EstablishmentDetails;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages.Establishments;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details;

public sealed class EstablishmentAgeRangeDisplayTests
{
    [Fact]
    public async Task Age_Range_Is_Displayed()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithAgeRange(low: 5, high: 11)
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent? displayedAgeRange = page.AgeRange();
        Assert.NotNull(displayedAgeRange);
        Assert.Equal("5 to 11", displayedAgeRange.Text);
    }
}
