using Microsoft.AspNetCore.Mvc;

namespace DfE.EducationProviderRegistry.Web.Mvc.Features.Faq.Controllers;

public class FaqController : Controller
{
    public IActionResult Index() => View();
}
