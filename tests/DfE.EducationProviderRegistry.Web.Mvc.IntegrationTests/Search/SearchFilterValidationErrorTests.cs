using DfE.Document.Abstractions;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering.Filters.Exceptions;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Search.TestDoubles;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.TestDoubles;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages.Search;
using DfE.EducationProviderRegistry.Web.SharedTests.Features.Search;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Search;

public sealed class SearchFilterValidationErrorTests
{
    [Theory]
    [InlineData(
        "age_range",
        ValidationErrorCode.LowerNotValid,
        "'From' age must be a number",
        "#filter-age-range-from")]
    [InlineData(
        "age_range",
        ValidationErrorCode.UpperNotValid,
        "'To' age must be a number",
        "#filter-age-range-to")]
    [InlineData(
        "opened_date",
        ValidationErrorCode.LowerNotValid,
        "'Open from' date must be a real date",
        "#filter-opened-date-from-day")]
    [InlineData(
        "opened_date",
        ValidationErrorCode.UpperNotValid,
        "'Open to' date must be a real date",
        "#filter-opened-date-to-day")]
    [InlineData(
        "closed_date",
        ValidationErrorCode.LowerNotValid,
        "'Closed from' date must be a real date",
        "#filter-closed-date-from-day")]
    [InlineData(
        "closed_date",
        ValidationErrorCode.UpperNotValid,
        "'Closed to' date must be a real date",
        "#filter-closed-date-to-day")]
    public async Task Displays_FilterValidationError(
        string filterKey,
        ValidationErrorCode errorCode,
        string expectedMessage,
        string expectedErrorTarget)
    {
        // Arrange
        UseCaseStub<SearchRequest, SearchResponse> useCase =
            SearchUseCaseTestDoubles.StubFailure(
                [],
                [
                    new FilterValidationError(filterKey, errorCode)
                ]);

        using WebApplicationFactory<Program> factory =
            WebApplicationFactoryProvider.StubUseCase(useCase);

        using HttpClient client = factory.CreateClient();

        using HttpRequestMessage message =
            SearchHttpRequestBuilder.Create()
                .WithBaseUri(factory.Server.BaseAddress)
                .WithIdentitySearchTerm("sch")
                .Build();

        // Act
        using HttpResponseMessage response =
            await client.SendAsync(
                message,
                TestContext.Current.CancellationToken);

        // Assert
        IQueryHandler queryHandler =
            new QueryHandler(
                SearchContext.From(
                    await response.AssertSuccessfulHtmlResponseAsync()));

        SearchResultsErrorComponent errorComponent = new(queryHandler);

        SearchErrors errors = errorComponent.Errors();

        Assert.Equal("There is a problem", errors.Heading);

        SearchError displayedError = Assert.Single(errors.Errors);

        Assert.Equal(expectedMessage, displayedError.Message);
        Assert.Equal(expectedErrorTarget, displayedError.ErrorTarget);
    }
}
