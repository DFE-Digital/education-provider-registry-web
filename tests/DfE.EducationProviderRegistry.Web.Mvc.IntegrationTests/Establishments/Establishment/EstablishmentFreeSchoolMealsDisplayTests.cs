using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.EstablishmentDetails;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages.Establishments;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details;

public sealed class EstablishmentFreeSchoolMealsDisplayTests
{
    [Fact]
    public async Task Free_School_Meals_Is_Displayed()
    {
        // Arrange
        EstablishmentDetailsModel establishment =
            EstablishmentDetailsBuilder.Create()
                .WithUrn(100000)
                .WithFreeSchoolMealsNumber(75)
                .WithFreeSchoolMealsPercentage(15.25m)
                .Build();

        // Act
        EstablishmentPage page =
            await EstablishmentPageHttpHelper.GetPage(establishment);

        // Assert
        TextContent? freeSchoolMeals = page.FreeSchoolMeals();

        Assert.NotNull(freeSchoolMeals);
        Assert.Equal("75 (15.25%)", freeSchoolMeals.Text);
    }
}
