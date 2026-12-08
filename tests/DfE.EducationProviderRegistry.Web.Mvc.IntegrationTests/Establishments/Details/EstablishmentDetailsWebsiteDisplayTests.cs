using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.EstablishmentDetails;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details;

public sealed class EstablishmentDetailsWebsiteDisplayTests
{
    [Theory]
    [InlineData(
        "https://test.example",
        "https://test.example")]
    [InlineData(
        "school.sh.example",
        "https://school.sh.example")]
    public async Task Website_Protocol_Is_Normalised(
        string seededWebsite,
        string linkedWebsite)
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithWebsite(seededWebsite)
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentDetailsPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent website =
            Assert.IsType<TextContent>(page.Website());

        Assert.Equal(seededWebsite, website.Text);

        Assert.NotNull(website.Link);
        Assert.Equal(linkedWebsite, website.Link.Url);
        Assert.True(website.Link.OpensInNewWindow);

        string[] externalLinkSecurityAttributes =
        [
            "noreferrer",
            "noopener"
        ];

        Assert.Equivalent(
            externalLinkSecurityAttributes,
            website.Link.SecurityAttributes);
    }

    [Fact]
    public async Task Website_Is_Not_Displayed_When_Not_Present()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithWebsite(null)
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentDetailsPageHttpHelper.GetPage(establishment);

        // Assert
        Assert.Null(page.Website());
    }
}
