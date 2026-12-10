using DfE.EducationProviderRegistry.Web.Mvc.Features.Shared;
using Microsoft.AspNetCore.Http;

namespace DfE.EducationProviderRegistry.Web.Mvc.UnitTests.Shared;

public sealed class HttpContextNavigationHelpersTests
{
    [Fact]
    public void IsDirectNavigation_WhenRefererIsMissing_ShouldReturnTrue()
    {
        // Arrange
        DefaultHttpContext context = new();

        context.Request.Host = new HostString(
            "education-provider.service.gov.uk");

        // Act
        bool result =
            HttpContextNavigationHelpers.IsDirectNavigation(context);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsDirectNavigation_WhenRefererIsInvalid_ShouldReturnTrue()
    {
        // Arrange
        DefaultHttpContext context = new();

        context.Request.Host = new HostString(
            "education-provider.service.gov.uk");

        context.Request.Headers.Referer =
            "not-a-valid-uri";

        // Act
        bool result =
            HttpContextNavigationHelpers.IsDirectNavigation(context);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsDirectNavigation_WhenRefererHostDiffers_ShouldReturnTrue()
    {
        // Arrange
        DefaultHttpContext context = new();

        context.Request.Host = new HostString(
            "education-provider.service.gov.uk");

        context.Request.Headers.Referer =
            "https://www.google.com/search";

        // Act
        bool result =
            HttpContextNavigationHelpers.IsDirectNavigation(context);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsDirectNavigation_WhenRefererHostMatches_ShouldReturnFalse()
    {
        // Arrange
        DefaultHttpContext context = new();

        context.Request.Host = new HostString(
            "education-provider.service.gov.uk");

        context.Request.Headers.Referer =
            "https://education-provider.service.gov.uk/search";

        // Act
        bool result =
            HttpContextNavigationHelpers.IsDirectNavigation(context);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsDirectNavigation_WhenRefererHostDiffersOnlyByCase_ShouldReturnFalse()
    {
        // Arrange
        DefaultHttpContext context = new();

        context.Request.Host = new HostString(
            "education-provider.service.gov.uk");

        context.Request.Headers.Referer =
            "https://EDUCATION-PROVIDER.SERVICE.GOV.UK/search";

        // Act
        bool result =
            HttpContextNavigationHelpers.IsDirectNavigation(context);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void GetInternalReferrer_WhenRefererIsMissing_ShouldReturnNull()
    {
        // Arrange
        DefaultHttpContext context = new();

        context.Request.Host = new HostString(
            "education-provider.service.gov.uk");

        // Act
        Uri? result =
            HttpContextNavigationHelpers.GetInternalReferrer(context);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetInternalReferrer_WhenRefererIsInvalid_ShouldReturnNull()
    {
        // Arrange
        DefaultHttpContext context = new();

        context.Request.Host = new HostString(
            "education-provider.service.gov.uk");

        context.Request.Headers.Referer =
            "not-a-valid-uri";

        // Act
        Uri? result =
            HttpContextNavigationHelpers.GetInternalReferrer(context);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetInternalReferrer_WhenRefererHostDiffers_ShouldReturnNull()
    {
        // Arrange
        DefaultHttpContext context = new();

        context.Request.Host = new HostString(
            "education-provider.service.gov.uk");

        context.Request.Headers.Referer =
            "https://www.google.com/search";

        // Act
        Uri? result =
            HttpContextNavigationHelpers.GetInternalReferrer(context);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetInternalReferrer_WhenRefererHostMatches_ShouldReturnUri()
    {
        // Arrange
        DefaultHttpContext context = new();

        context.Request.Host = new HostString(
            "education-provider.service.gov.uk");

        context.Request.Headers.Referer =
            "https://education-provider.service.gov.uk/search?page=1";

        // Act
        Uri? result =
            HttpContextNavigationHelpers.GetInternalReferrer(context);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(
            "/search?page=1",
            result.PathAndQuery);
    }

    [Fact]
    public void GetInternalReferrer_WhenRefererHostDiffersOnlyByCase_ShouldReturnUri()
    {
        // Arrange
        DefaultHttpContext context = new();

        context.Request.Host = new HostString(
            "education-provider.service.gov.uk");

        context.Request.Headers.Referer =
            "https://EDUCATION-PROVIDER.SERVICE.GOV.UK/search";

        // Act
        Uri? result =
            HttpContextNavigationHelpers.GetInternalReferrer(context);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(
            "/search",
            result.PathAndQuery);
    }

    [Theory]
    [InlineData("ftp://education-provider.service.gov.uk/search")]
    [InlineData("file:///tmp/test")]
    [InlineData("mailto:test@example.com")]
    public void GetInternalReferrer_WhenSchemeIsNotHttpOrHttps_ShouldReturnNull(
     string referer)
    {
        // Arrange
        DefaultHttpContext context = new();

        context.Request.Host = new HostString(
            "education-provider.service.gov.uk");

        context.Request.Headers.Referer =
            referer;

        // Act
        Uri? result =
            HttpContextNavigationHelpers.GetInternalReferrer(context);

        // Assert
        Assert.Null(result);
    }
}
