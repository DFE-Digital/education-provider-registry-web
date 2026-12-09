using Microsoft.AspNetCore.Mvc;

namespace DfE.EducationProviderRegistry.Web.Mvc.Features.Guidance.Controllers;

public class GuidanceController : Controller
{
    public IActionResult Index() => View();
}
