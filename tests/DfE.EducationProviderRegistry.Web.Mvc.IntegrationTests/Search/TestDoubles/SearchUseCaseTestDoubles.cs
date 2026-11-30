using DfE.Core.Libraries.CleanArchitecture.Application;
using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Search;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Search;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.TestDoubles;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Search.TestDoubles;

internal static class SearchUseCaseTestDoubles
{
    internal static (UseCaseStub<SearchRequest, SearchResponse> useCase, SearchResponse response) StubResponse()
    {
        SearchResults<SearchAggregateResults, SearchFacets> result = SearchResultsTestDouble.Stub();

        SearchResponse response =
            new(result.Results!, result.FacetResults, result.TotalCount, []);

        UseCaseResponse<SearchResponse> stubbedResponse = UseCaseResponse<SearchResponse>.Success(response);

        UseCaseStub<SearchRequest, SearchResponse> useCase = new(stubbedResponse);

        return (useCase, response);
    }

    internal static UseCaseStub<SearchRequest, SearchResponse> StubResponse(
        SearchAggregateResults searchResults,
        SearchFacets facets)
    {
        SearchResponse response =
            new(searchResults, facets, searchResults.Count, []);

        UseCaseResponse<SearchResponse> stubbedResponse =
            UseCaseResponse<SearchResponse>.Success(response);

        return new UseCaseStub<SearchRequest, SearchResponse>(stubbedResponse);
    }

    internal static UseCaseStub<SearchRequest, SearchResponse> StubFailure(IReadOnlyList<string> filters, IReadOnlyCollection<FilterValidationError> validationErrors)
    {
        SearchResponse failedSearchResponse =
            new(
                searchProviderResults: null,
                facetedResults: null,
                0,
                filters,
                validationErrors);

        UseCaseResponse<SearchResponse> stubbedResponse =
            UseCaseResponse<SearchResponse>.Failure(
                model: failedSearchResponse,
                error: "failure");

        return new UseCaseStub<SearchRequest, SearchResponse>(stubbedResponse);
    }
}
