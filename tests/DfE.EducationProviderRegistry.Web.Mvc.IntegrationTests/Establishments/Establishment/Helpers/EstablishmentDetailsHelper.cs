using DfE.Core.Libraries.CleanArchitecture.Application;
using DfE.Document.Abstractions;
using DfE.Document.Anglesharp;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.UseCases.GetEstablishmentByUrn;
using DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.TestDoubles;
using DfE.EducationProviderRegistry.Web.PageComponents.Pages.Establishments;
using DfE.EducationProviderRegistry.Web.SharedTests.Features.EstablishmentDetails;

namespace DfE.EducationProviderRegistry.Web.Mvc.IntegrationTests.Establishments.Details.Helpers;

internal static class EstablishmentPageHttpHelper
{
    public static async Task<EstablishmentPage> GetPage(EstablishmentDetailsModel stubEstablishment)
    {
        EstablishmentDetailsReadModel readModel = new()
        {
            Establishment = stubEstablishment
        };

        UseCaseResponse<EstablishmentDetailsReadModel> stubResponse =
            UseCaseResponse<EstablishmentDetailsReadModel>.Success(readModel);

        UseCaseStub<
            GetEstablishmentByUrnRequest,
            EstablishmentDetailsReadModel> stubUseCase = new(stubResponse);

        using WebApplicationFactory<Program> factory =
            WebApplicationFactoryProvider.StubUseCase(stubUseCase);

        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage response =
            await client.GetAsync(
                EstablishmentRoutes.EstablishmentByUrn(
                    stubEstablishment.Identifiers.Urn),
                TestContext.Current.CancellationToken);

        IHtmlDocument document =
            await response.AssertSuccessfulHtmlResponseAsync();

        return new EstablishmentPage(
            new QueryHandler(
                SearchContext.From(document)));
    }
}
