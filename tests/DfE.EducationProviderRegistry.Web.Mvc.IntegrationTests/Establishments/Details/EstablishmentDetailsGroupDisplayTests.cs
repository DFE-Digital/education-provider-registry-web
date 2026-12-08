using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.EstablishmentDetails;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details;

public sealed class EstablishmentDetailsGroupDisplayTests
{
    [Fact]
    public async Task Group_Is_Displayed_As_Link()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithGroupName("TEST ACADEMY TRUST")
                .WithGroupUid("1234")
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentDetailsPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent group =
            Assert.IsType<TextContent>(page.Group());

        Assert.Equal("Test Academy Trust", group.Text);

        Assert.NotNull(group.Link);
        Assert.Equal("/groups/1234", group.Link.Url);
        Assert.False(group.Link.OpensInNewWindow);
    }

    [Fact]
    public async Task Group_Is_Not_Displayed_When_Not_Present()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithGroupUid(null)
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentDetailsPageHttpHelper.GetPage(establishment);

        // Assert
        Assert.Null(page.Group());
    }
}
