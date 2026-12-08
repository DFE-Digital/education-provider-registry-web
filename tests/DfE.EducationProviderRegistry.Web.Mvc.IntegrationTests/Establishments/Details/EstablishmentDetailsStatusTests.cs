using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.EstablishmentDetails;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details;

public sealed class EstablishmentDetailsStatusDisplayTests
{
    [Theory]
    [InlineData(
        EstablishmentStatus.Open,
        "Open on 01 September 2020")]
    [InlineData(
        EstablishmentStatus.ProposedToOpen,
        "Proposed to open on 01 September 2020")]
    public async Task Opening_Status_Is_Displayed(EstablishmentStatus status, string expectedStatus)
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithStatus(status)
                .WithOpenedDate(new DateOnly(2020, 9, 1))
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentDetailsPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent statusValue =
            Assert.IsType<TextContent>(page.Status());

        Assert.Equal(expectedStatus, statusValue.Text);
    }

    [Theory]
    [InlineData(
        EstablishmentStatus.Closed,
        "Closed on 31 August 2025")]
    [InlineData(
        EstablishmentStatus.OpenButProposedToClose,
        "Open but proposed to close on 31 August 2025")]
    public async Task Closing_Status_Is_Displayed(EstablishmentStatus status, string expectedStatus)
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithStatus(status)
                .WithClosedDate(new DateOnly(2025, 8, 31))
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentDetailsPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent statusValue =
            Assert.IsType<TextContent>(page.Status());

        Assert.Equal(expectedStatus, statusValue.Text);
    }

    [Fact]
    public async Task Status_Is_Not_Displayed_When_Status_Is_Not_Present()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithStatus(null)
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentDetailsPageHttpHelper.GetPage(establishment);

        // Assert
        Assert.Null(page.Status());
    }
}
