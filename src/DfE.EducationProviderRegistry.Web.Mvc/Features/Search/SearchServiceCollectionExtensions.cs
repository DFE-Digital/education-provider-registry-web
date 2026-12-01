using System.Collections.ObjectModel;
using DfE.Core.Libraries.CrossCutting.Mapper;
using DfE.EducationProviderRegistry.Core.Query.Search;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Filter;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Search;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Search.Mappers;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Search.Services;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Search.ViewModels.Request;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Search.ViewModels.Results;
using DfE.EducationProviderRegistry.Web.ViewComponents.Table;

namespace DfE.EducationProviderRegistry.Web.Mvc.Features.Search;

internal static class SearchServiceCollectionExtensions
{
    internal static IServiceCollection AddSearch(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        // Core
        services
            .AddApplicationSearchDependencies(configuration)
            .AddInfraSearchDependencies(configuration);

        services.AddInfraSearchFilterDependencies(configuration);

        // Presentation
        services
            .AddSingleton<
                IMapper<
                    SearchResultsMappingContext,
                    SearchResultsViewModel>,
                SearchResultsToViewModelMapper>()
            .AddSingleton<
                IMapper<
                    FacetResultsMappingContext,
                    IReadOnlyCollection<IFilterViewModel>>,
                FacetResultsToViewModelMapper>()
            .AddSingleton<
                IMapper<
                    AvailableFiltersMappingContext,
                    IReadOnlyCollection<IFilterViewModel>>,
                AvailableFiltersToViewModelMapper>()
            .AddSingleton<
                IMapper<
                    IReadOnlyCollection<SearchAggregateResult>,
                    List<GovUkTable>>,
                SearchAggregateResultsToViewModelMapper>()
            .AddSingleton<
                IMapper<
                    Dictionary<string, List<string>>?,
                    ReadOnlyCollection<FilterRequest>>,
                SelectedFacetsToFilterRequestsMapper>()
            .AddSingleton<
                IMapper<
                    SearchRequestViewModel,
                    ReadOnlyCollection<FilterRequest>>,
                SearchFiltersToFilterRequestsMapper>()
            .AddSingleton<ISearchFilterSelectionHandler, SearchFilterSelectionHandler>()
            .AddSingleton<ISearchAggregateCategoryToModelMapper, SearchAggregateCategoryEstablishmentMapper>()
            .AddSingleton<ISearchAggregateCategoryToModelMapper, SearchAggregateCategoryGroupMapper>();

        return services;
    }
}
