using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.EstablishmentDetails;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages.Establishments;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details;

public sealed class EstablishmentOfstedDisplayTests
{
    [Fact]
    public async Task Ofsted_Report_Is_Displayed_As_External_Link()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithStatus(EstablishmentStatus.Open)
                .WithOpenedDate(new DateOnly(2020, 9, 1))
                .WithType("Community school")
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent ofsted =
            Assert.IsType<TextContent>(page.Ofsted());

        Assert.Equal("View Ofsted report", ofsted.Text);
        Assert.NotNull(ofsted.Link);

        Assert.Equal(
            "https://www.ofsted.gov.uk/oxedu_providers/full/(urn)/100000",
            ofsted.Link.Url);

        Assert.True(ofsted.Link.OpensInNewWindow);

        string[] externalLinkSecurityAttributes =
        [
            "noreferrer",
            "noopener"
        ];

        Assert.Equivalent(
            externalLinkSecurityAttributes,
            ofsted.Link.SecurityAttributes);
    }
}
