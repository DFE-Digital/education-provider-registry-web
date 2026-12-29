using AngleSharp.Html.Dom;
using DfE.Document.Abstractions;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Groups;
using DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Groups;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;
using DfE.EducationProviderRegistry.Web.SharedTests.AngleSharp.Extensions;
using DfE.EducationProviderRegistry.Web.SharedTests.Features.Groups;

namespace DfE.EducationProviderRegistry.Web.Mvc.SystemTests.Groups;

public sealed class GetGroupByUidTests : WebApplicationFactoryBaseSystemTest
{
    public GetGroupByUidTests(IServiceProvider provider) : base(provider)
    {
    }

    [Fact]
    public async Task Get_Group_Displays_Group()
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;

        GroupAggregate group =
            GroupAggregateBuilder.Create()
                .WithGroupUid(1234)
                .Build();

        GroupAggregateSeedData seed = new()
        {
            Group = group
        };

        await DatabaseFixture.SeedAsync<IEnumerable<GroupAggregateSeedData>, GroupAggregates>([seed], ct);

        using HttpClient client = Factory.CreateClient();

        HttpRequestMessage message = new(HttpMethod.Get, GroupRoutes.GroupByUid(group.GroupUid));

        // Act
        HttpResponseMessage response = await client.SendAsync(message, ct);

        // Assert
        IHtmlDocument document = await response.AssertSuccessfulHtmlResponseAsync();

        GroupPage page =
            new(
                new QueryHandler(
                    SearchContext.From(document)));

        Assert.Equal(group.Name, page.GroupName().Text);
    }

    [Fact]
    public async Task Get_Group_Displays_GroupEducationProviders()
    {
        CancellationToken ct = TestContext.Current.CancellationToken;

        long matchingGroupUid = 1234;

        GroupAggregate group =
            GroupAggregateBuilder.Create()
                .WithGroupUid(matchingGroupUid)
                .Build();

        GroupEstablishmentAggregate matchingGroupEstablishment = new()
        {
            GroupEstablishmentAggregateId = 1L,
            EstablishmentName = "Test Establishment",
            EstablishmentUrn = "123456",
            GroupUid = matchingGroupUid,
        };

        GroupEstablishmentAggregate nonmatchingGroupEstablishment = new()
        {
            GroupEstablishmentAggregateId = 2L,
            EstablishmentName = "Test Establishment 2",
            EstablishmentUrn = "123457",
            GroupUid = matchingGroupUid + 1,
        };

        GroupAggregateSeedData seed = new()
        {
            Group = group,
            Establishments = [matchingGroupEstablishment, nonmatchingGroupEstablishment]
        };

        await DatabaseFixture.SeedAsync<IEnumerable<GroupAggregateSeedData>, GroupAggregates>([seed], ct);

        using HttpClient client = Factory.CreateClient();

        HttpRequestMessage message = new(HttpMethod.Get, GroupRoutes.GroupByUid(group.GroupUid));

        // Act
        HttpResponseMessage response = await client.SendAsync(message, ct);

        // Assert
        IHtmlDocument document = await response.AssertSuccessfulHtmlResponseAsync();

        GroupPage page =
            new(
                new QueryHandler(
                    SearchContext.From(document)));

        GroupEstablishment displayedEstablishment = Assert.Single(page.Establishments());

        Assert.Equal("123456", displayedEstablishment.Urn);
    }

    [Fact]
    public async Task Get_Group_Displays_Governors()
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;

        GroupAggregate group =
            GroupAggregateBuilder.Create()
                .WithGroupUid(1234)
                .Build();

        IReadOnlyCollection<GroupGovernorAggregate> matchingGroupGovernors = [
            GroupGovernorAggregateBuilder.Create()
                .WithGovernorId("GOV001")
                .WithGroupUid(group.GroupUid)
                .Build(),
            GroupGovernorAggregateBuilder.Create()
                .WithGovernorId("GOV002")
                .WithGroupUid(group.GroupUid)
                .Build()
        ];
        
        GroupGovernorAggregate nonMatchingGroupGovernor =
            GroupGovernorAggregateBuilder.Create()
                .WithGovernorId("GOV003")
                .WithGroupUid(group.GroupUid + 1)
                .Build();

        IReadOnlyCollection<GroupGovernorAggregate> governors = [
            nonMatchingGroupGovernor,
            ..matchingGroupGovernors
        ];

        GroupAggregateSeedData seed = new()
        {
            Group = group,
            Governors = governors
        };

        await DatabaseFixture.SeedAsync<IEnumerable<GroupAggregateSeedData>, GroupAggregates>([seed], ct);

        using HttpClient client = Factory.CreateClient();

        HttpRequestMessage message = new(HttpMethod.Get, GroupRoutes.GroupByUid(group.GroupUid));

        // Act
        HttpResponseMessage response = await client.SendAsync(message, ct);

        // Assert
        IHtmlDocument document = await response.AssertSuccessfulHtmlResponseAsync();

        GroupPage page =
            new(
                new QueryHandler(
                    SearchContext.From(document)));

        IReadOnlyCollection<GroupGovernor> governersDisplayed = page.Governors();

        Assert.Equal(
            expected: matchingGroupGovernors.Select(g => g.GovernorId).Order(),
            actual: governersDisplayed.Select(t => t.GovernorId).Order());
    }
}
