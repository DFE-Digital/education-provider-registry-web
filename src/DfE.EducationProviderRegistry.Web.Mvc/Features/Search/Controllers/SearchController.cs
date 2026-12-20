using System.Collections.ObjectModel;
using DfE.Core.Libraries.CleanArchitecture.Application;
using DfE.Core.Libraries.CrossCutting.Mapper;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Filter;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Sort;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Search.Mappers;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Search.Services;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Search.ViewModels.Request;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Search.ViewModels.Results;
using Microsoft.AspNetCore.Mvc;

namespace DfE.EducationProviderRegistry.Web.Mvc.Features.Search.Controllers;

[Route("search")]
public sealed class SearchController : Controller
{
    private const string ZipContentType = "application/zip";
    private const string ZipExtension = ".zip";

    private readonly IUseCase<SearchRequest, UseCaseResponse<SearchResponse>> _searchUseCase;
    private readonly IUseCase<SearchDownloadRequest, UseCaseResponse<SearchDownloadResponse>> _downloadUseCase;
    private readonly IMapper<SearchResultsMappingContext, SearchResultsViewModel> _searchResponseToViewModelMapper;
    private readonly IMapper<SearchRequestViewModel, ReadOnlyCollection<FilterRequest>> _selectedFiltersToFiltersRequestsMapper;
    private readonly ISearchFilterSelectionHandler _searchFilterSelectionHandler;

    public SearchController(
        IUseCase<SearchRequest, UseCaseResponse<SearchResponse>> searchUseCase,
        IUseCase<SearchDownloadRequest, UseCaseResponse<SearchDownloadResponse>> downloadUseCase,
        IMapper<SearchResultsMappingContext, SearchResultsViewModel> searchResponseToViewModelMapper,
        IMapper<SearchRequestViewModel, ReadOnlyCollection<FilterRequest>> selectedFiltersToFiltersRequestsMapper,
        ISearchFilterSelectionHandler searchFilterSelectionHandler)
    {
        ArgumentNullException.ThrowIfNull(searchUseCase);
        ArgumentNullException.ThrowIfNull(downloadUseCase);
        ArgumentNullException.ThrowIfNull(searchResponseToViewModelMapper);
        ArgumentNullException.ThrowIfNull(selectedFiltersToFiltersRequestsMapper);
        ArgumentNullException.ThrowIfNull(searchFilterSelectionHandler);

        _searchUseCase = searchUseCase;
        _downloadUseCase = downloadUseCase;
        _searchResponseToViewModelMapper = searchResponseToViewModelMapper;
        _selectedFiltersToFiltersRequestsMapper = selectedFiltersToFiltersRequestsMapper;
        _searchFilterSelectionHandler = searchFilterSelectionHandler;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        return View("Index", new SearchRequestViewModel());
    }

    [HttpGet("results")]
    public async Task<IActionResult> Search(
        SearchRequestViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Results", new SearchResultsViewModel
            {
                SearchRequest = model,
                PrimarySearchTerms = model.What,
                SecondarySearchTerms = model.What,
                SelectedSortDirection = model.Sort,
                TotalSearchResults = 0,
                SearchAggregateResults = []
            });
        }

        SearchResultsViewModel updatedModel = await BuildSearchResultsViewModelAsync(
            model,
            cancellationToken);

        return View("Results", updatedModel);
    }

    [HttpPost("results/download")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DownloadResults(
        [FromForm] SearchRequestViewModel model,
        CancellationToken cancellationToken)
    {
        using CancellationTokenSource linkedCts =
            CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken, HttpContext.RequestAborted);

        ReadOnlyCollection<SearchTermRequest> searchTerms = BuildSearchTerms(model);
        SortOrder sortOrder = BuildSortOrder(model);
        ReadOnlyCollection<FilterRequest> searchFilterRequests = BuildFilterRequests(model);

        SearchDownloadRequest downloadRequest =
            new(
                searchTerms,
                searchFilterRequests,
                sortOrder);

        UseCaseResponse<SearchDownloadResponse> downloadResponse =
            await _downloadUseCase
                .HandleRequestAsync(downloadRequest, linkedCts.Token);

        DatasetFile? downloadedFile = downloadResponse.Model?.DownloadedFile;

        if (downloadResponse.SuccessfulRequest && downloadedFile?.FileStream is not null)
        {
            string fileName = ResolveZipFileName(downloadedFile);

            return File(
                downloadedFile.FileStream,
                contentType: ZipContentType,
                fileDownloadName: fileName);
        }

        ModelState.AddModelError(
            string.Empty,
            downloadResponse.ErrorMessage ??
            "The search results download could not be generated.");

        SearchResultsViewModel updatedModel =
            await BuildSearchResultsViewModelAsync(
                model,
                linkedCts.Token,
                searchTerms,
                sortOrder,
                searchFilterRequests);

        return View("Results", updatedModel);
    }

    private static string ResolveZipFileName(DatasetFile downloadedFile)
    {
        string fallback =
            $"Establishment_Results_{DateTime.Now:yyyyMMdd_HHmmss}{ZipExtension}";

        string? candidate = downloadedFile.Filename;

        if (string.IsNullOrWhiteSpace(candidate) ||
            string.Equals(candidate.Trim(), "zip", StringComparison.OrdinalIgnoreCase))
        {
            return fallback;
        }

        string trimmed = Path.GetFileName(candidate.Trim());

        if (string.IsNullOrWhiteSpace(trimmed) ||
            string.Equals(trimmed, "zip", StringComparison.OrdinalIgnoreCase))
        {
            return fallback;
        }

        return trimmed.EndsWith(ZipExtension, StringComparison.OrdinalIgnoreCase)
            ? trimmed
            : $"{trimmed}{ZipExtension}";
    }

    private async Task<SearchResultsViewModel> BuildSearchResultsViewModelAsync(
        SearchRequestViewModel model,
        CancellationToken cancellationToken,
        ReadOnlyCollection<SearchTermRequest>? existingSearchTerms = null,
        SortOrder? existingSortOrder = null,
        ReadOnlyCollection<FilterRequest>? existingFilterRequests = null)
    {
        ReadOnlyCollection<SearchTermRequest> searchTerms =
            existingSearchTerms ?? BuildSearchTerms(model);

        SortOrder sortOrder =
            existingSortOrder ?? BuildSortOrder(model);

        ReadOnlyCollection<FilterRequest> searchFilterRequests =
            existingFilterRequests ?? BuildFilterRequests(model);

        SearchRequest searchRequest = new(
            searchTerms,
            searchFilterRequests,
            sortOrder,
            model.Offset,
            model.RecordsPerPage);

        UseCaseResponse<SearchResponse> searchResponse =
            await _searchUseCase.HandleRequestAsync(searchRequest, cancellationToken);

        SearchResultsViewModel updatedModel =
            _searchResponseToViewModelMapper.Map(
                new SearchResultsMappingContext(
                    model,
                    searchResponse));

        ModelState.Clear();

        FilterValidationErrors
            .Apply(ModelState, searchResponse.Model.ValidationErrors);

        return updatedModel;
    }

    private static ReadOnlyCollection<SearchTermRequest> BuildSearchTerms(SearchRequestViewModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new ReadOnlyCollection<SearchTermRequest>(
        [
            new SearchTermRequest("what", model.What!),
            new SearchTermRequest("where", model.Where!),
        ]);
    }

    private static SortOrder BuildSortOrder(SearchRequestViewModel model)
    {
        string sortDirection = model.Sort switch
        {
            "za" => "desc",
            _ => "asc"
        };

        return new SortOrder(
            sortField: "TO_BE_DEFINED",
            sortDirection: sortDirection,
            validSortFields:
            [
                "TO_BE_DEFINED"
            ]);
    }

    private ReadOnlyCollection<FilterRequest> BuildFilterRequests(SearchRequestViewModel model)
    {
        _searchFilterSelectionHandler.Handle(model);
        return _selectedFiltersToFiltersRequestsMapper.Map(model);
    }
}
