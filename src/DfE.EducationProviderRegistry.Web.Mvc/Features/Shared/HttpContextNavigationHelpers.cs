namespace DfE.EducationProviderRegistry.Web.Mvc.Features.Shared;

public static class HttpContextNavigationHelpers
{
    public static bool IsDirectNavigation(HttpContext context) =>
        GetInternalReferrer(context) is null;

    public static Uri? GetInternalReferrer(HttpContext context)
    {
        // Browser may omit the referrer. Compare hosts because the app may be behind a proxy.
        string? referrerHeader = context.Request.Headers.Referer;

        if (Uri.TryCreate(referrerHeader, UriKind.Absolute, out Uri? referrerUri) &&
            referrerUri.Scheme is "http" or "https" &&
            referrerUri.Host.Equals(context.Request.Host.Host, StringComparison.OrdinalIgnoreCase))
        {
            return referrerUri;
        }

        return null;
    }
}
