using DfE.Document.Abstractions;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering.Filters.Exceptions;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Search.TestDoubles;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.TestDoubles;
using DfE.EducationProviderRegistry.Web.PageComponents;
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

        Assert.Equal("There is a problem", errors.Heading.Text);

        TextContent displayedError = Assert.Single(errors.Errors);

        Assert.Equal(expectedMessage, displayedError.Text);
        Assert.Equal(expectedErrorTarget, displayedError.Link!.Url);
    }


    [Theory]
    [InlineData(
        ValidationErrorCode.LowerNotValid,
        "'From' age must be a number")]
    [InlineData(
        ValidationErrorCode.UpperNotValid,
        "'To' age must be a number")]
    public async Task Displays_NumberRange_FilterValidationError(
        ValidationErrorCode errorCode,
        string expectedMessage)
    {
        // Arrange
        UseCaseStub<SearchRequest, SearchResponse> useCase =
            SearchUseCaseTestDoubles.StubFailure(
                filters: ["age_range"],
                validationErrors:
                [
                    new FilterValidationError(
                    "age_range",
                    errorCode)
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

        SearchFiltersComponent filtersComponent = new(queryHandler);

        Filter filter =
            filtersComponent
                .GetFilters()
                .Single(filter => filter.Name == "Age range");

        Assert.Single(
            filter.Errors,
            error => error.Contains(expectedMessage));
    }

    [Theory]
    [InlineData(
        "opened_date",
        ValidationErrorCode.LowerNotValid,
        "Opened date",
        "'Open from' date must be a real date")]
    [InlineData(
        "opened_date",
        ValidationErrorCode.UpperNotValid,
        "Opened date",
        "'Open to' date must be a real date")]
    [InlineData(
        "closed_date",
        ValidationErrorCode.LowerNotValid,
        "Closed date",
        "'Closed from' date must be a real date")]
    [InlineData(
        "closed_date",
        ValidationErrorCode.UpperNotValid,
        "Closed date",
        "'Closed to' date must be a real date")]
    public async Task Displays_DateRange_FilterValidationError(
        string filterKey,
        ValidationErrorCode errorCode,
        string filterName,
        string expectedMessage)
    {
        // Arrange
        UseCaseStub<SearchRequest, SearchResponse> useCase =
            SearchUseCaseTestDoubles.StubFailure(
                filters: [filterKey],
                validationErrors: [
                    new FilterValidationError(
                    filterKey,
                    errorCode)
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

        SearchFiltersComponent filtersComponent = new(queryHandler);

        Filter filter =
            filtersComponent
                .GetFilters()
                .Single(filter => filter.Name == filterName);

        Assert.Single(
            filter.Errors,
            error => error.Contains(expectedMessage));
    }
}
