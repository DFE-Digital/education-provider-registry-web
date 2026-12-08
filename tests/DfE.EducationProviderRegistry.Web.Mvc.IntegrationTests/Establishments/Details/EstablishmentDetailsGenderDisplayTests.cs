using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.EstablishmentDetails;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details;

public sealed class EstablishmentDetailsGenderDisplayTests
{
    [Fact]
    public async Task Gender_Is_Displayed()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithGender("Mixed")
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentDetailsPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent gender =
            Assert.IsType<TextContent>(page.Gender());

        Assert.Equal("Mixed", gender.Text);
    }
}
