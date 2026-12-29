using System.Net;
using DfE.Core.Libraries.CleanArchitecture.Application;
using DfE.Document.Abstractions;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.GroupDetails;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.UseCases.GetGroupByUid;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.UseCases.GetGroupByUid.Response;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Establishments;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.TestDoubles;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages;
using DfE.EducationProviderRegistry.Web.SharedTests.Features.Groups;
using DfE.EducationProviderRegistry.Web.SharedTests.TestDoubles.Groups;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Groups;

public sealed class GroupPageTests
{

    [Fact]
    // middleware turns StatusCode(500) into a 404
    public async Task GetGroupPage_UseCaseFailure_ReturnsNotFound()
    {
        // Arrange
        const long groupUid = 12345;

        UseCaseResponse<GroupReadModelResponse> stubResponse =
            UseCaseResponse<GroupReadModelResponse>.Failure(
                model: new GroupReadModelResponse
                {
                    Group = null
                },
                error: "Group retrieval failed.");

        UseCaseStub<GetGroupByGroupUidRequest, GroupReadModelResponse> stubUseCase =
            new(stubResponse);

        using WebApplicationFactory<Program> factory =
            WebApplicationFactoryProvider.StubUseCase(stubUseCase);

        using HttpClient client = factory.CreateClient();

        // Act
        using HttpResponseMessage httpResponseMessage =
            await client.GetAsync(
                requestUri: GroupRoutes.GroupByUid(groupUid),
                cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            httpResponseMessage.StatusCode);
    }

    [Fact]
    public async Task GetGroupPage_GroupNotFound_ReturnsNotFound()
    {
        // Arrange
        const long groupUid = 12345;

        UseCaseResponse<GroupReadModelResponse> stubResponse =
            UseCaseResponse<GroupReadModelResponse>.Success(
                new GroupReadModelResponse
                {
                    Group = null
                });

        UseCaseStub<GetGroupByGroupUidRequest, GroupReadModelResponse> stubUseCase =
            new(stubResponse);

        using WebApplicationFactory<Program> factory =
            WebApplicationFactoryProvider.StubUseCase(stubUseCase);

        using HttpClient client = factory.CreateClient();

        // Act
        using HttpResponseMessage httpResponseMessage =
            await client.GetAsync(
                requestUri: GroupRoutes.GroupByUid(groupUid),
                cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            httpResponseMessage.StatusCode);
    }

    [Fact]
    public async Task GetGroupPage_NoLinkedEstablishments_Displayed_No_Establishments()
    {
        // Arrange
        GroupReadModel readModel =
            GroupReadModelBuilder.Create().Build();

        UseCaseResponse<GroupReadModelResponse> stubResponse =
                UseCaseResponse<GroupReadModelResponse>.Success(
                    new GroupReadModelResponse()
                    {
                        Group = readModel
                    });

        UseCaseStub<GetGroupByGroupUidRequest, GroupReadModelResponse> stubUseCase = new(stubResponse);

        using WebApplicationFactory<Program> factory = WebApplicationFactoryProvider.StubUseCase(stubUseCase);

        using HttpClient client = factory.CreateClient();

        // Act
        using HttpResponseMessage httpResponseMessage =
            await client.GetAsync(
                requestUri: GroupRoutes.GroupByUid(readModel.GroupUID),
                cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        using IHtmlDocument document = await httpResponseMessage.AssertSuccessfulHtmlResponseAsync();
        GroupPage page = new(
            new QueryHandler(
                SearchContext.From(document)));

        Assert.Empty(page.Establishments());
        Assert.Equal("No centres are currently recorded for this group.", page.NoEstablishmentsMessage());
    }

    [Fact]
    public async Task GetGroupPage_DisplaysLinkedEstablishments()
    {
        // Arrange
        IReadOnlyList<EstablishmentReadModel> stubbedResponseModels =
            EstablishmentReadModelTestDoubles.Create(count: 3);

        GroupReadModel readModel =
            GroupReadModelBuilder.Create()
                .WithEstablishment(stubbedResponseModels[0])
                .WithEstablishment(stubbedResponseModels[1])
                .WithEstablishment(stubbedResponseModels[2])
                .Build();

        UseCaseResponse<GroupReadModelResponse> stubResponse =
                UseCaseResponse<GroupReadModelResponse>.Success(
                    new GroupReadModelResponse()
                    {
                        Group = readModel
                    });

        UseCaseStub<GetGroupByGroupUidRequest, GroupReadModelResponse> stubUseCase = new(stubResponse);

        using WebApplicationFactory<Program> factory = WebApplicationFactoryProvider.StubUseCase(stubUseCase);

        using HttpClient client = factory.CreateClient();

        // Act
        using HttpResponseMessage httpResponseMessage =
            await client.GetAsync(
                requestUri: GroupRoutes.GroupByUid(readModel.GroupUID),
                cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        using IHtmlDocument document = await httpResponseMessage.AssertSuccessfulHtmlResponseAsync();
        GroupPage page = new(
            new QueryHandler(
                SearchContext.From(document)));

        IReadOnlyCollection<GroupEstablishment> displayedEstablishments = page.Establishments();

        Assert.Equal(stubbedResponseModels.Count, displayedEstablishments.Count);

        foreach (EstablishmentReadModel expected in stubbedResponseModels)
        {
            GroupEstablishment actual =
                Assert.Single(
                    displayedEstablishments,
                    establishment => establishment.Urn == expected.Urn);

            Assert.Equal(expected.Name, actual.Name);
            Assert.Equal(expected.Urn, actual.Urn);

            Assert.Equal(
                expected: EstablishmentRoutes.Details(expected.Urn).ToString(),
                actual: actual.Link.Url);

            Assert.False(actual.Link.OpensInNewWindow);
            Assert.Empty(actual.Link.SecurityAttributes);
        }
    }

    [Fact]
    public async Task GetGroupPage_DisplaysGovernors()
    {
        // Arrange
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);

        GovernorReadModel officer =
            GovernorReadModelBuilder.Create()
                .WithIdentifier("GOV001")
                .WithFullName("Test Officer")
                .WithRole("Accounting Officer")
                .WithStartDate(today.AddYears(-2))
                .WithTitle("Mr")
                .WithAppointedBy(null)
                .Build();

        GovernorReadModel trustee =
            GovernorReadModelBuilder.Create()
                .WithIdentifier("GOV002")
                .WithFullName("Test Trustee")
                .WithRole("Trustee")
                .WithStartDate(today.AddYears(-2))
                .WithTitle("Mrs")
                .Build();

        GovernorReadModel historicTrustee =
            GovernorReadModelBuilder.Create()
                .WithIdentifier("GOV003")
                .WithFullName("Former Trustee")
                .WithRole("Trustee")
                .WithStartDate(today.AddYears(-3))
                .WithEndDate(today.AddMonths(-6))
                .WithTitle("Dr")
                .Build();

        GovernorReadModel member =
            GovernorReadModelBuilder.Create()
                .WithIdentifier("GOV004")
                .WithFullName("Test Member")
                .WithRole("Member")
                .WithStartDate(today.AddYears(-2))
                .WithTitle("Ms")
                .Build();

        GroupReadModel readModel =
            GroupReadModelBuilder.Create()
                .WithGovernor(officer)
                .WithGovernor(trustee)
                .WithGovernor(historicTrustee)
                .WithGovernor(member)
                .Build();

        UseCaseResponse<GroupReadModelResponse> stubResponse =
            UseCaseResponse<GroupReadModelResponse>.Success(
                new GroupReadModelResponse
                {
                    Group = readModel
                });

        UseCaseStub<GetGroupByGroupUidRequest, GroupReadModelResponse> stubUseCase =
            new(stubResponse);

        using WebApplicationFactory<Program> factory =
            WebApplicationFactoryProvider.StubUseCase(stubUseCase);

        using HttpClient client = factory.CreateClient();

        // Act
        using HttpResponseMessage httpResponseMessage =
            await client.GetAsync(
                requestUri: GroupRoutes.GroupByUid(readModel.GroupUID),
                cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        using IHtmlDocument document =
            await httpResponseMessage.AssertSuccessfulHtmlResponseAsync();

        GroupPage page = new(
            new QueryHandler(
                SearchContext.From(document)));

        Assert.Collection(
            page.Governors(),
            governor =>
            {
                Assert.Equal(GovernorRoleGrouping.Officer, governor.Role);
                Assert.Equal("Mr Test Officer", governor.Name);
                Assert.Equal("GOV001", governor.GovernorId);
            },
            governor =>
            {
                Assert.Equal(GovernorRoleGrouping.Trustee, governor.Role);
                Assert.Equal("Mrs Test Trustee (Trustee)", governor.Name);
                Assert.Equal("GOV002", governor.GovernorId);
            },
            governor =>
            {
                Assert.Equal(GovernorRoleGrouping.TrusteeLeftInLastYear, governor.Role);
                Assert.Equal("Dr Former Trustee (Trustee)", governor.Name);
                Assert.Equal("GOV003", governor.GovernorId);
            },
            governor =>
            {
                Assert.Equal(GovernorRoleGrouping.Members, governor.Role);
                Assert.Equal("Ms Test Member", governor.Name);
                Assert.Equal("GOV004", governor.GovernorId);
            });
    }
}
