using AngleSharp.Html.Dom;
using DfE.Document.Abstractions;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Search.Configuration;
using DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Search;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using DfE.EducationProviderRegistry.Web.PageComponents;
using DfE.EducationProviderRegistry.Web.PageComponents.GovUk;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages.Search;
using DfE.EducationProviderRegistry.Web.SharedTests.AngleSharp.Extensions;
using DfE.EducationProviderRegistry.Web.SharedTests.Features.Search;
using Microsoft.Extensions.Configuration;

namespace DfE.EducationProviderRegistry.Web.Mvc.SystemTests.Search;

public sealed class SearchResultsTests : WebApplicationFactoryBaseSystemTest
{
    public SearchResultsTests(IServiceProvider provider) : base(provider)
    {
    }

    protected override void ConfigureApplicationConfiguration(IConfigurationBuilder configurationBuilder)
    {
        SearchUseCaseConfigurationBuilder builder =
            SearchUseCaseConfigurationBuilder.Create()
            .WithSearchTerm(
                "what",
                (field) =>
                field.WithFieldName(nameof(SearchAggregate.ProviderName))
                    .AppendContainsMatchBehaviour())
            .WithSearchTerm(
                "where",
                (field) =>
                    field.WithFieldName(nameof(SearchAggregate.Postcode))
                        .AppendStartsWithMatchBehaviour());

        configurationBuilder.AddInMemoryCollection(builder.Build());
    }

    [Fact]
    public async Task Results_Returned_When_Search_By_What_Term()
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;

        SearchAggregate match =
            SearchAggregateBuilder.Create()
                .WithProviderName("school 1")
                .SetValue(nameof(SearchAggregate.StatusName), "Open")
                .Build();

        SearchAggregate doesNotMatch =
            SearchAggregateBuilder.Create()
                .WithProviderName("College")
                .SetValue(nameof(SearchAggregate.StatusName), "Open")
                .Build();

        SearchAggregate[] seed = [match, doesNotMatch];

        await DatabaseFixture.SeedAsync<IEnumerable<SearchAggregate>, SearchableSearchAggregates>(seed, ct);

        using HttpClient client = Factory.CreateClient();

        using HttpRequestMessage message =
            SearchHttpRequestBuilder.Create()
                .WithBaseUri(Factory.Server.BaseAddress)
                .WithIdentitySearchTerm("sch")
                .Build();

        // Act
        using HttpResponseMessage response = await client.SendAsync(message, ct);

        // Assert
        using IHtmlDocument document = await response.AssertSuccessfulHtmlResponseAsync();

        IQueryHandler query = new QueryHandler(SearchContext.From(document));

        SearchResultsComponent resultsComponent = new(query);
        SearchResult displayedResult = Assert.Single(resultsComponent.GetSearchResults());
        Assert.Equal("school 1", displayedResult.Name.Text);
    }

    [Fact]
    public async Task Results_Returned_When_Search_By_Where_Term()
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;

        SearchAggregate match1 =
            SearchAggregateBuilder.Create()
                .WithPostcode("BA22 6AS")
                .SetValue(nameof(SearchAggregate.StatusName), "Open")
                    .Build();

        SearchAggregate match2 =
            SearchAggregateBuilder.Create()
                .WithPostcode("ba2 2aw")
                .SetValue(nameof(SearchAggregate.StatusName), "Open")
                    .Build();

        SearchAggregate doesNotMatch =
            SearchAggregateBuilder.Create()
                .WithPostcode("B2 2aw")
                .SetValue(nameof(SearchAggregate.StatusName), "Open")
                    .Build();

        SearchAggregate[] seed = [match1, match2, doesNotMatch];

        await DatabaseFixture.SeedAsync<IEnumerable<SearchAggregate>, SearchableSearchAggregates>(seed, ct);

        using HttpClient client = Factory.CreateClient();

        using HttpRequestMessage message =
            SearchHttpRequestBuilder.Create()
                .WithBaseUri(Factory.Server.BaseAddress)
                .WithLocationTerm("ba2")
                .Build();

        // Act
        using HttpResponseMessage response = await client.SendAsync(message, ct);

        // Assert
        using IHtmlDocument document = await response.AssertSuccessfulHtmlResponseAsync();
        IQueryHandler query = new QueryHandler(SearchContext.From(document));

        SearchResultsComponent resultsComponent = new(query);
        IReadOnlyList<SearchResult> searchResults = resultsComponent.GetSearchResults();
        IReadOnlyList<string> searchResultNames = searchResults.Select(t => t.Name.Text).ToList();

        Assert.Equal(2, searchResults.Count);
        Assert.Contains(match1.ProviderName, searchResultNames);
        Assert.Contains(match2.ProviderName, searchResultNames);
    }

    [Fact]
    public async Task Results_Returned_When_Search_By_Multiple_Terms()
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;

        SearchAggregate match1 =
            SearchAggregateBuilder.Create()
                .WithProviderName("school 1")
                .WithPostcode("SW11 1EW")
                .SetValue(nameof(SearchAggregate.StatusName), "Open")
                .Build();

        SearchAggregate match2 =
            SearchAggregateBuilder.Create()
                .WithProviderName("My School")
                .WithPostcode("SW11 5LP")
                .SetValue(nameof(SearchAggregate.StatusName), "Open")
                .Build();

        SearchAggregate doesNotMatch =
            SearchAggregateBuilder.Create()
                .WithProviderName("College")
                .WithPostcode("SW11 5LP")
                .SetValue(nameof(SearchAggregate.StatusName), "Open")
                .Build();

        SearchAggregate[] seed = [match1, match2, doesNotMatch];

        await DatabaseFixture.SeedAsync<IEnumerable<SearchAggregate>, SearchableSearchAggregates>(seed, ct);

        using HttpClient client = Factory.CreateClient();

        using HttpRequestMessage message =
            SearchHttpRequestBuilder.Create()
                .WithBaseUri(Factory.Server.BaseAddress)
                .WithIdentitySearchTerm("sch")
                .WithLocationTerm("SW11")
                .Build();

        // Act
        using HttpResponseMessage response = await client.SendAsync(message, ct);

        // Assert
        using IHtmlDocument document = await response.AssertSuccessfulHtmlResponseAsync();
        IQueryHandler query = new QueryHandler(SearchContext.From(document));

        SearchResultsComponent resultsComponent = new(query);

        IReadOnlyList<SearchResult> searchResults = resultsComponent.GetSearchResults();
        IReadOnlyList<string> searchResultNames = searchResults.Select(t => t.Name.Text).ToList();

        Assert.Equal(2, searchResults.Count);
        Assert.Contains(match1.ProviderName, searchResultNames);
        Assert.Contains(match2.ProviderName, searchResultNames);
    }

    [Fact]
    public async Task Results_Paged_When_Page_Requested()
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;

        IReadOnlyCollection<SearchAggregate> seed = SearchAggregateTestDouble.CreateResults(count: 14, namePrefix: "school");

        await DatabaseFixture.SeedAsync<IEnumerable<SearchAggregate>, SearchableSearchAggregates>(seed, ct);

        using HttpClient client = Factory.CreateClient();

        using HttpRequestMessage message =
            SearchHttpRequestBuilder.Create()
                .WithBaseUri(Factory.Server.BaseAddress)
                .WithIdentitySearchTerm("sch")
                .WithPage(2)
                .Build();

        // Act
        using HttpResponseMessage response = await client.SendAsync(message, ct);

        // Assert
        using IHtmlDocument document = await response.AssertSuccessfulHtmlResponseAsync();

        IQueryHandler query = new QueryHandler(SearchContext.From(document));

        SearchResultsComponent resultsComponent = new(query);
        GovUkPaginationComponent component = new(query);

        IReadOnlyList<SearchResult> searchResults = resultsComponent.GetSearchResults();

        Assert.Equal(4, searchResults.Count);
        Assert.Equal(2, component.Pages()!.Current);
    }

    [Fact]
    public async Task Results_Sorted_When_Results_Sort_Applied()
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;

        IReadOnlyCollection<SearchAggregate> seed = SearchAggregateTestDouble.CreateResults(count: 101, namePrefix: "school");

        await DatabaseFixture.SeedAsync<IEnumerable<SearchAggregate>, SearchableSearchAggregates>(seed, ct);

        using HttpClient client = Factory.CreateClient();

        using HttpRequestMessage message =
            SearchHttpRequestBuilder.Create()
                .WithBaseUri(Factory.Server.BaseAddress)
                .WithIdentitySearchTerm("sch")
                .WithSortDirection("za")
                .Build();

        // Act
        using HttpResponseMessage response = await client.SendAsync(message, ct);

        // Assert
        using IHtmlDocument document = await response.AssertSuccessfulHtmlResponseAsync();

        IQueryHandler query = new QueryHandler(SearchContext.From(document));

        SearchResultsComponent resultsComponent = new(query);
        IReadOnlyList<SearchResult> searchResults = resultsComponent.GetSearchResults();

        List<SearchAggregate> sortedSeedResults = [.. seed.OrderByDescending(t => t.ProviderName)];

        const int defaultPageSize = 10;

        Assert.Equal(
            sortedSeedResults.Select(t => t.ProviderName).Take(defaultPageSize),
            searchResults.Select(t => t.Name.Text));
    }

    [Fact]
    public async Task Establishment_Result_Displayed_When_Searched_For()
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;

        SearchAggregate match =
            SearchAggregateBuilder.Create()
                .WithEstablishment()
                .WithProviderName("school 1")
                .WithProviderTypeName("Multi Academy Trust")
                .WithUrn(100_000)
                .WithAddress("1 test street, testville, TE1 5ST")
                .WithLocalAuthorityName("Stub local authority")
                .WithGroupName("TEST GROUP name")
                .WithGroupUid("1234")
                .SetValue(nameof(SearchAggregate.StatusName), "Open")
                .Build();

        await DatabaseFixture.SeedAsync<IEnumerable<SearchAggregate>, SearchableSearchAggregates>([match], ct);

        using HttpClient client = Factory.CreateClient();

        using HttpRequestMessage message =
            SearchHttpRequestBuilder.Create()
                .WithBaseUri(Factory.Server.BaseAddress)
                .WithIdentitySearchTerm("sch")
                .Build();

        // Act
        using HttpResponseMessage response = await client.SendAsync(message, ct);

        // Assert
        using IHtmlDocument document = await response.AssertSuccessfulHtmlResponseAsync();
        IQueryHandler query = new QueryHandler(SearchContext.From(document));

        SearchResultsComponent resultsComponent = new(query);

        SearchResult displayedResult = Assert.Single(resultsComponent.GetSearchResults());
        List<(TextContent key, TextContent value)> displayedResultContent = [.. displayedResult.Values];
        Assert.Equal("school 1", displayedResult.Name.Text);

        Assert.Equal("URN", displayedResultContent[0].key.Text);
        Assert.Equal("100000", displayedResultContent[0].value.Text);

        Assert.Equal("Type", displayedResultContent[1].key.Text);
        Assert.Equal("Multi Academy Trust", displayedResultContent[1].value.Text);

        Assert.Equal("Address", displayedResultContent[2].key.Text);
        Assert.Equal("1 test street, testville, TE1 5ST", displayedResultContent[2].value.Text);

        Assert.Equal("Local authority", displayedResultContent[3].key.Text);
        Assert.Equal("Stub local authority", displayedResultContent[3].value.Text);

        Assert.Equal("Part of group", displayedResultContent[4].key.Text);
        Assert.Equal("Test Group Name", displayedResultContent[4].value.Text);

        Assert.Equal("/groups/1234", displayedResultContent[4].value.Link!.Url);
        Assert.False(displayedResultContent[4].value.Link!.OpensInNewWindow);
        Assert.Empty(displayedResultContent[4].value.Link!.SecurityAttributes);
    }

    [Fact]
    public async Task Group_Result_Displayed_When_Searched_For()
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;

        SearchAggregate match =
            SearchAggregateBuilder.Create()
                .WithGroup()
                .WithProviderName("group 1")
                .WithProviderId(1234)
                .WithGroupName("group 1")
                .WithGroupUid("1234")
                .WithProviderTypeName("STUB-provider-type")
                .WithAddress("1 test street, testville, TE1 5ST")
                .WithAcademyCount(97)
                .SetValue(nameof(SearchAggregate.StatusName), "Open")
                .Build();

        await DatabaseFixture.SeedAsync<IEnumerable<SearchAggregate>, SearchableSearchAggregates>([match], ct);

        using HttpClient client = Factory.CreateClient();

        using HttpRequestMessage message =
            SearchHttpRequestBuilder.Create()
                .WithBaseUri(Factory.Server.BaseAddress)
                .WithIdentitySearchTerm("group")
                .Build();

        // Act
        using HttpResponseMessage response = await client.SendAsync(message, ct);

        // Assert
        using IHtmlDocument document = await response.AssertSuccessfulHtmlResponseAsync();
        IQueryHandler query = new QueryHandler(SearchContext.From(document));

        SearchResultsComponent resultsComponent = new(query);

        SearchResult displayedResult = Assert.Single(resultsComponent.GetSearchResults());
        Assert.Equal("group 1", displayedResult.Name.Text);
        Assert.Equal("/groups/1234", displayedResult.Name.Link!.Url);

        Assert.Collection(
            displayedResult.Values,
            row => Assert.Equal(("UID", "1234"), (row.key.Text, row.value.Text)),
            row => Assert.Equal(("Address", "1 test street, testville, TE1 5ST"), (row.key.Text, row.value.Text)),
            row => Assert.Equal(("Academies", "97"), (row.key.Text, row.value.Text)),
            row => Assert.Equal(("Education group type", "STUB-provider-type"), (row.key.Text, row.value.Text))
        );
    }
}
