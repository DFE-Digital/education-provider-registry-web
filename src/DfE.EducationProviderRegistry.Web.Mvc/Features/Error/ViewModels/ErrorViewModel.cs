namespace DfE.EducationProviderRegistry.Web.Mvc.Features.Error.ViewModels;

public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
