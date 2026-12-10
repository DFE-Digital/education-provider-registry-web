using AngleSharp.Common;
using AngleSharp.Html.Dom;
using DfE.Document.Abstractions;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Search;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages.Establishments;
using DfE.EducationProviderRegistry.Web.SharedTests.AngleSharp.Extensions;
using DfE.EducationProviderRegistry.Web.SharedTests.Features.EstablishmentDetails;
using DfE.EducationProviderRegistry.Web.SharedTests.Features.Search;

namespace DfE.EducationProviderRegistry.Web.Mvc.SystemTests.Establishments;

public sealed class GetEstablishmentByUrnTests : WebApplicationFactoryBaseSystemTest
{
    public GetEstablishmentByUrnTests(IServiceProvider provider) : base(provider)
    {
    }

    [Fact]
    public async Task Get_Establishment_Displays_Establishment()
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;

        EstablishmentAggregate establishment = EstablishmentAggregateTestDoubles.Stub();

        EstablishmentAggregateSeedData seed = new()
        {
            Establishment = establishment
        };

        await DatabaseFixture.SeedAsync<IEnumerable<EstablishmentAggregateSeedData>, EstablishmentAggregates>([seed], ct);

        using HttpClient client = Factory.CreateClient();

        HttpRequestMessage message = new(HttpMethod.Get, EstablishmentRoutes.EstablishmentByUrn(establishment.Urn));

        // Act
        HttpResponseMessage response = await client.SendAsync(message, ct);

        // Assert
        IHtmlDocument document = await response.AssertSuccessfulHtmlResponseAsync();

        EstablishmentPage page =
            new(
                new QueryHandler(
                    SearchContext.From(document)));

        Assert.Equal(establishment.Name, page.Name().Text);
    }

    [Fact]
    public async Task Get_Establishment_Displays_Governors()
    {
        // Arrange
        CancellationToken ct = TestContext.Current.CancellationToken;

        EstablishmentAggregate establishment = EstablishmentAggregateTestDoubles.Stub();

        EstablishmentGovernorAggregate governor1 = EstablishmentGovernorAggregateBuilder.Create()
                .WithEstablishmentUrn(long.Parse(establishment.Urn))
                .WithGovernorId("GOV001")
                .Build();

        EstablishmentGovernorAggregate governor2 = EstablishmentGovernorAggregateBuilder.Create()
                .WithEstablishmentUrn(long.Parse(establishment.Urn))
                .WithGovernorId("GOV002")
                .Build();

        IReadOnlyCollection<EstablishmentGovernorAggregate> governors = [governor1, governor2];

        EstablishmentAggregateSeedData seed = new()
        {
            Establishment = establishment,
            Governors = governors
        };

        await DatabaseFixture.SeedAsync<IEnumerable<EstablishmentAggregateSeedData>, EstablishmentAggregates>([seed], ct);

        using HttpClient client = Factory.CreateClient();

        HttpRequestMessage message = new(HttpMethod.Get, EstablishmentRoutes.EstablishmentByUrn(establishment.Urn));

        // Act
        HttpResponseMessage response = await client.SendAsync(message, ct);

        // Assert
        IHtmlDocument document = await response.AssertSuccessfulHtmlResponseAsync();

        EstablishmentPage page =
            new(
                new QueryHandler(
                    SearchContext.From(document)));

        IReadOnlyCollection<EstablishmentGovernanceTab.Governor> governersDisplayed =
            [.. page.Governance
                .BoardOfGovernors()
                .Concat(page.Governance.GovernorsLeftInLastYear())];

        string[] governorIds = [.. governersDisplayed.Select(t => t.GovernorId)];

        Assert.Equal(
            expected: governors.Select(t => t.GovernorId).Order(),
            actual: governersDisplayed.Select(t => t.GovernorId).Order());
    }
}
