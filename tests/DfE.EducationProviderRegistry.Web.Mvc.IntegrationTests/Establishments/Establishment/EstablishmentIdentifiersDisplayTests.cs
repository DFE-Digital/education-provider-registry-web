using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.EstablishmentDetails;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages.Establishments;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details;


public sealed class EstablishmentIdentifiersDisplayTests
{
    [Fact]
    public async Task Identifiers_Are_Displayed()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithUkprn("12345678")
                .WithDfeNumber("801/1234")
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent identifiers = page.Identifiers();

        Assert.Contains("LAESTAB", identifiers.Text);
        Assert.Contains("8011234", identifiers.Text);
        Assert.Contains("UKPRN", identifiers.Text);
        Assert.Contains("12345678", identifiers.Text);
        Assert.Contains("URN", identifiers.Text);
        Assert.Contains("100000", identifiers.Text);
    }
}
