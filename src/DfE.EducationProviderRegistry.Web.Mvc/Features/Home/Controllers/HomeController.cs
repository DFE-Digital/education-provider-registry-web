using Microsoft.AspNetCore.Mvc;

namespace DfE.EducationProviderRegistry.Web.Mvc.Features.Home.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
