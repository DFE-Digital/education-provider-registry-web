using Microsoft.AspNetCore.Mvc;

namespace DfE.EducationProviderRegistry.Web.Mvc.Features.Glossary.Controllers;

public class GlossaryController : Controller
{
    public IActionResult Index() => View();
}
