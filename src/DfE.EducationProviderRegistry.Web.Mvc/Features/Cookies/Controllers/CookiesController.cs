using System.Text.Json;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Cookies.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DfE.EducationProviderRegistry.Web.Mvc.Features.Cookies.Controllers;

[Route("cookies")]
public class CookiesController : Controller
{
    private const string CookieName = "cookies_policy";
    private const int CookieExpiryDays = 365;

    [HttpGet("")]
    public IActionResult Index([FromQuery] bool saved = false)
    {
        CookiesViewModel viewModel = new()
        {
            Analytics = ReadAnalyticsConsent(),
            Saved = saved
        };

        return View(viewModel);
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public IActionResult Save(bool? analytics, [FromForm] string? returnUrl = null)
    {
        bool accepted = analytics == true;

        CookieOptions options = new()
        {
            Expires = DateTimeOffset.UtcNow.AddDays(CookieExpiryDays),
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = true,
            HttpOnly = true,
            Path = "/"
        };

        string json = JsonSerializer.Serialize(new { analytics = accepted });

        Response.Cookies.Append(CookieName, json, options);

        if (returnUrl is not null && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        

        return RedirectToAction(nameof(Index), new { saved = true });
    }

    private bool? ReadAnalyticsConsent()
    {
        string? raw = Request.Cookies[CookieName];

        if (raw is null)
        {
            return null;
        }

        try
        {
            string decoded = Uri.UnescapeDataString(raw);
            using JsonDocument document = JsonDocument.Parse(decoded);
            JsonElement root = document.RootElement;
            return root.GetProperty("analytics").GetBoolean();
        }
        catch
        {
            return null;
        }
    }
}
