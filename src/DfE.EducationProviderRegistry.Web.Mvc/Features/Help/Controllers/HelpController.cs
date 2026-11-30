using Microsoft.AspNetCore.Mvc;

namespace DfE.EducationProviderRegistry.Web.Mvc.Features.Help.Controllers;

public class HelpController : Controller
{
    public IActionResult Index() => View();
}
