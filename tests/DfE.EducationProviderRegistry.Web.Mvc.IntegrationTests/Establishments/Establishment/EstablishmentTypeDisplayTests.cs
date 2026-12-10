using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.EstablishmentDetails;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages.Establishments;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details;

public sealed class EstablishmentTypeDisplayTests
{
    [Fact]
    public async Task Type_Is_Displayed()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithType("Community school")
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent type =
            Assert.IsType<TextContent>(page.Type());

        Assert.Equal("Community school", type.Text);
    }
}
