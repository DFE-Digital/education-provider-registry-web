namespace DfE.EducationProviderRegistry.Web.Mvc.Features.Cookies.ViewModels;

public sealed record CookiesViewModel(
    bool? Analytics = null,
    bool Saved = false);
