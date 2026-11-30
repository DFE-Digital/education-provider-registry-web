using Microsoft.AspNetCore.Mvc;

namespace DfE.EducationProviderRegistry.Web.Mvc.Features.Accessibility.Controllers;

public class AccessibilityController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
