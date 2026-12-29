using DfE.EducationProviderRegistry.Web.Mvc.Features.Shared.Filters.Breadcrumbs.Models;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Shared.Filters.Breadcrumbs.Options;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Shared.Filters.Breadcrumbs.Resolvers;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Shared.Filters.Breadcrumbs.Store;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Shared.Filters.Breadcrumbs.Tracking;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DfE.EducationProviderRegistry.Web.Mvc.Features.Shared.Filters.Breadcrumbs;

public sealed class BreadcrumbResultFilter : IAsyncResultFilter
{
    private readonly IBreadcrumbRouteResolver _routeResolver;
    private readonly IBreadcrumbTitleResolver _titleResolver;
    private readonly IBreadcrumbJourneyStore _journeyStore;
    private readonly IBreadcrumbTracker _tracker;

    public BreadcrumbResultFilter(
        IBreadcrumbRouteResolver routeResolver,
        IBreadcrumbTitleResolver titleResolver,
        IBreadcrumbJourneyStore journeyStore,
        IBreadcrumbTracker tracker)
    {
        ArgumentNullException.ThrowIfNull(routeResolver);
        ArgumentNullException.ThrowIfNull(titleResolver);
        ArgumentNullException.ThrowIfNull(journeyStore);
        ArgumentNullException.ThrowIfNull(tracker);

        _routeResolver = routeResolver;
        _titleResolver = titleResolver;
        _journeyStore = journeyStore;
        _tracker = tracker;
    }

    public async Task OnResultExecutionAsync(
        ResultExecutingContext context,
        ResultExecutionDelegate next)
    {
        if (context.Result is not ViewResult viewResult)
        {
            await next();
            return;
        }

        if (!_routeResolver.TryResolveRule(
            context.HttpContext.Request.Path,
            out BreadcrumbRouteRule? rule))
        {
            await next();
            return;
        }

        ArgumentNullException.ThrowIfNull(rule);
        Uri? referrer = HttpContextNavigationHelpers.GetInternalReferrer(context.HttpContext);
        bool resetJourney = rule.JourneyResetMode == BreadcrumbJourneyResetMode.Always ||
            (rule.JourneyResetMode == BreadcrumbJourneyResetMode.DirectNavigationOnly && referrer is null);

        if (resetJourney)
            _journeyStore.Clear();

        BreadcrumbJourney journey = _journeyStore.Load();
        if (!resetJourney &&
            journey is not null &&
            referrer is not null &&
            rule.BaseJourney.Count is 0)
            RestoreReferrerJourney(journey, referrer);


        string title = _titleResolver.Resolve(rule, viewResult);
        string currentUrl =
            $"{context.HttpContext.Request.Path}{context.HttpContext.Request.QueryString}";

        BreadcrumbItem currentBreadcrumbItem = new(title, currentUrl);

        _tracker.Track(journey, rule, currentBreadcrumbItem);

        _journeyStore.Save(journey);

        await next();
    }

    private void RestoreReferrerJourney(BreadcrumbJourney journey, Uri referrer)
    {
        // Browser back can restore a apge without requesting it again, leaving later pages in the session
        string referrerUrl = referrer.PathAndQuery;
        int referrerIndex = journey.Items.FindLastIndex(item =>
            item.Url.Equals(referrerUrl, StringComparison.Ordinal));

        if (referrerIndex >= 0)
        {
            int firstStaleIndex = referrerIndex + 1;
            journey.Items.RemoveRange(firstStaleIndex, journey.Items.Count - firstStaleIndex);
            return;
        }

        // a cached results page can refer to an earlier search whose URL is no longer in the session
        if (!referrerUrl.StartsWith("//", StringComparison.Ordinal) &&
            _routeResolver.TryResolveRule(PathString.FromUriComponent(referrer), out BreadcrumbRouteRule? referrerRule) &&
            referrerRule is { BaseJourney.Count: > 0 } &&
            !string.IsNullOrWhiteSpace(referrerRule.Title))
        {
            _tracker.Track(journey, referrerRule, new(referrerRule.Title, referrerUrl));
        }
    }
}
