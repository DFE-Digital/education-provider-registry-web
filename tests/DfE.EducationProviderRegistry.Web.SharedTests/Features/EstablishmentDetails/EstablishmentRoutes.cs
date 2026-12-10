namespace DfE.EducationProviderRegistry.Web.SharedTests.Features.EstablishmentDetails;

public static class EstablishmentRoutes
{
    public static Uri EstablishmentByUrn(string urn) => new($"establishments/{urn}", UriKind.Relative);
}
