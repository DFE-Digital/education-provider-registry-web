using System.Text.Json;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Cookies.Controllers;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Cookies.ViewModels;
using DfE.EducationProviderRegistry.Web.Mvc.UnitTests.Features.Cookies.TestDoubles;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Routing;

namespace DfE.EducationProviderRegistry.Web.Mvc.UnitTests.Features.Cookies.Controllers;

public sealed class CookiesControllerTests
{
    private const string CookieName = "cookies_policy";

    [Fact]
    public void Index_ReturnsView_WithCorrectViewModel_WhenSavedFalse()
    {
        // arrange
        DefaultHttpContext httpContext = new();
        CookiesController controller = CreateController(httpContext);

        // act
        IActionResult result = controller.Index(saved: false);

        // assert
        ViewResult view = Assert.IsType<ViewResult>(result);
        CookiesViewModel model = Assert.IsType<CookiesViewModel>(view.Model);
        Assert.Null(model.Analytics);
        Assert.False(model.Saved);
    }

    [Fact]
    public void Index_ReturnsView_WithCorrectViewModel_WhenSavedTrue()
    {
        // arrange
        DefaultHttpContext httpContext = new();
        CookiesController controller = CreateController(httpContext);

        // act
        IActionResult result = controller.Index(saved: true);

        // assert
        ViewResult view = Assert.IsType<ViewResult>(result);
        CookiesViewModel model = Assert.IsType<CookiesViewModel>(view.Model);
        Assert.Null(model.Analytics);
        Assert.True(model.Saved);
    }

    [Fact]
    public void Save_SetsCookie_WithAnalyticsTrue_WhenAnalyticsIsTrue()
    {
        // arrange
        DefaultHttpContext httpContext = new();
        CookiesController controller = CreateController(httpContext);

        // act
        IActionResult result = controller.Save(true);
        string header = httpContext.Response.Headers.SetCookie.ToString();
        string json = CookieHeaderParserTestDouble.ExtractJson(header);
        JsonDocument doc = JsonDocument.Parse(json);

        // assert
        Assert.IsType<RedirectToActionResult>(result);
        Assert.False(string.IsNullOrEmpty(header));
        Assert.True(doc.RootElement.GetProperty("analytics").GetBoolean());
    }

    [Fact]
    public void Save_SetsCookie_WithAnalyticsFalse_WhenAnalyticsIsNull()
    {
        // arrange
        DefaultHttpContext httpContext = new();
        CookiesController controller = CreateController(httpContext);

        // act
        IActionResult result = controller.Save(null);
        string header = httpContext.Response.Headers.SetCookie.ToString();
        string json = CookieHeaderParserTestDouble.ExtractJson(header);
        JsonDocument doc = JsonDocument.Parse(json);

        // assert
        Assert.IsType<RedirectToActionResult>(result);
        Assert.False(string.IsNullOrEmpty(header));
        Assert.False(doc.RootElement.GetProperty("analytics").GetBoolean());
    }

    [Fact]
    public void ReadAnalyticsConsent_ReturnsNull_WhenCookieMissing()
    {
        // arrange
        DefaultHttpContext httpContext = new();
        CookiesController controller = CreateController(httpContext);

        // act
        bool? result =
            CookiesControllerInvokerTestDouble
                .InvokeReadAnalyticsConsent(controller);

        // assert
        Assert.Null(result);
    }

    [Fact]
    public void ReadAnalyticsConsent_ReturnsNull_WhenCookieMalformed()
    {
        // arrange
        DefaultHttpContext httpContext = new();
        httpContext.Request.Cookies = new RequestCookieCollectionStub
        {
            { CookieName, Uri.EscapeDataString("{not valid json") }
        };

        CookiesController controller = CreateController(httpContext);

        // act
        bool? result =
            CookiesControllerInvokerTestDouble
                .InvokeReadAnalyticsConsent(controller);

        // assert
        Assert.Null(result);
    }

    [Fact]
    public void ReadAnalyticsConsent_ReturnsNull_WhenAnalyticsPropertyMissing()
    {
        // arrange
        DefaultHttpContext httpContext = new();
        httpContext.Request.Cookies = new RequestCookieCollectionStub
        {
            { CookieName, Uri.EscapeDataString("{\"somethingElse\": true}" )}
        };

        CookiesController controller = CreateController(httpContext);

        // act
        bool? result =
            CookiesControllerInvokerTestDouble
                .InvokeReadAnalyticsConsent(controller);

        // assert
        Assert.Null(result);
    }

    [Fact]
    public void ReadAnalyticsConsent_ReturnsTrue_WhenAnalyticsTrue()
    {
        // arrange
        DefaultHttpContext httpContext = new();
        httpContext.Request.Cookies = new RequestCookieCollectionStub
        {
            { CookieName, Uri.EscapeDataString("{\"analytics\": true}") }
        };

        CookiesController controller = CreateController(httpContext);

        // act
        bool? result =
            CookiesControllerInvokerTestDouble
                .InvokeReadAnalyticsConsent(controller);

        //assert
        Assert.True(result);
    }

    [Fact]
    public void ReadAnalyticsConsent_ReturnsFalse_WhenAnalyticsFalse()
    {
        // arrange
        DefaultHttpContext httpContext = new();
        httpContext.Request.Cookies = new RequestCookieCollectionStub
        {
            { CookieName, Uri.EscapeDataString("{\"analytics\": false}") }
        };

        CookiesController controller = CreateController(httpContext);

        // act
        bool? result =
            CookiesControllerInvokerTestDouble
                .InvokeReadAnalyticsConsent(controller);

        // assert
        Assert.False(result);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Save_WithLocalReturnUrl_SetsCookieAndRedirectsToOriginalPage(bool analytics)
    {
        const string returnUrl = "/some-page";
        DefaultHttpContext httpContext = new();
        CookiesController controller = CreateController(httpContext);

        IActionResult result = controller.Save(analytics, returnUrl);

        LocalRedirectResult redirect = Assert.IsType<LocalRedirectResult>(result);
        Assert.Equal(returnUrl, redirect.Url);

        string header = httpContext.Response.Headers.SetCookie.ToString();
        Assert.StartsWith($"{CookieName}=", header);

        string json = CookieHeaderParserTestDouble.ExtractJson(header);
        using JsonDocument doc = JsonDocument.Parse(json);
        Assert.Equal(analytics, doc.RootElement.GetProperty("analytics").GetBoolean());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("https://example.com/search")]
    [InlineData("//example.com/search")]
    public void Save_WithoutLocalReturnUrl_RedirectsToCookiesWithConfirmation(string? returnUrl)
    {
        DefaultHttpContext httpContext = new();
        CookiesController controller = CreateController(httpContext);

        IActionResult result = controller.Save(
            analytics: true,
            returnUrl: returnUrl);

        RedirectToActionResult redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(CookiesController.Index), redirect.ActionName);
        Assert.True(Assert.IsType<bool>(redirect.RouteValues?["saved"]));

    }

    private static CookiesController CreateController(DefaultHttpContext httpContext)
    {
        ControllerContext controllerContext = new()
        {
            HttpContext = httpContext,
            RouteData = new(),
            ActionDescriptor = new()
        };

        return new CookiesController
        {
            ControllerContext = controllerContext,
            Url = new UrlHelper(controllerContext)
        };
    }
}
