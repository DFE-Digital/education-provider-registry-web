using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.EstablishmentDetails;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details;

public sealed class EstablishmentDetailsResourcedProvisionDisplayTests
{
    [Fact]
    public async Task Resourced_Provision_Is_Displayed()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithSenProvision("Resourced provision")
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentDetailsPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent? resourcedProvision = page.ResourcedProvision();

        Assert.NotNull(resourcedProvision);
        Assert.Equal("Resourced provision", resourcedProvision.Text);
    }
}
