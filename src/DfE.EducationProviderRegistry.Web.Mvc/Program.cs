using DfE.Core.Libraries.CleanArchitecture.Application;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using DfE.EducationProviderRegistry.Core.Query.Download;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.BackgroundWorker;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.CsvExporter;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.DownloadQueue;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Context;
using DfE.EducationProviderRegistry.Web.Mvc.Extensions;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Download;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Download.Datasets.Views;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Establishments;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Groups;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Search;
using DfE.EducationProviderRegistry.Web.Mvc.Features.Shared.Filters.Breadcrumbs;
using DfE.EducationProviderRegistry.Web.Mvc.Middleware;
using DfE.EducationProviderRegistry.Web.Mvc.Settings;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddControllersWithViews(options =>
    {
        options.Filters.AddService<BreadcrumbResultFilter>();
    })
    .AddRazorOptions((options) =>
    {
        options.ViewLocationExpanders.Add(new FeatureViewLocationExpander());
    })
    .AddApplicationPart(typeof(
        DfE.EducationProviderRegistry.Web.ViewComponents.Table.GovUkTableViewComponent).Assembly);

builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});

builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.MinimumSameSitePolicy = SameSiteMode.Strict;
    options.HttpOnly = HttpOnlyPolicy.Always;
    options.Secure = CookieSecurePolicy.Always;
});

builder.Services
    .AddEstablishments()
    .AddGroups()
    .AddSearch(builder.Configuration)
    .AddPostgresDatabase(builder.Configuration)
    .AddDownloadDatasets();

builder.Services.Configure<ClaritySettings>(
    builder.Configuration.GetSection(nameof(ClaritySettings))
);

builder.Services.Configure<GoogleAnalyticsSettings>(
    builder.Configuration.GetSection(nameof(GoogleAnalyticsSettings))
);

builder.Services.Configure<RazorViewEngineOptions>(options =>
{
    options.ViewLocationExpanders.Add(new DownloadDatasetsViewLocationExpander());
});

builder.Services.AddDistributedMemoryCache();
builder.Services.AddHttpContextAccessor();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<ISession>(provider =>
    provider.GetRequiredService<IHttpContextAccessor>().HttpContext!.Session);

builder.Services.AddBreadcrumbDependencies(builder.Configuration);

// -------------------------------------------------------------------------
// Search download & background export pipeline
// -------------------------------------------------------------------------
builder.Services.AddSearchDownloadDependencies(builder.Configuration);

builder.Services.AddTransient<
    IUseCase<SearchDownloadRequest, UseCaseResponse<SearchDownloadResponse>>,
    SearchDownloadResultUseCase>();

// Ensure non-generic DbContext resolves if required by QueryEngine / Exporter
builder.Services.TryAddScoped<DbContext>(provider =>
    provider.GetRequiredService<EducationProviderRegistryDbContext>());

builder.Services.TryAddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
builder.Services.AddHostedService<QueuedHostedService>();
builder.Services.TryAddScoped<IPostgresCsvExporter, PostgresCsvExporter>();
builder.Services.TryAddTransient(
    typeof(IFileDownloadBackgroundService<>),
    typeof(FileDownloadBackgroundService<>));

builder.Services
    .AddOptions<Dictionary<string, ConfiguredSpecificationProfile>>()
    .Bind(builder.Configuration.GetSection("ExportProfiles"))
    .Validate(
        profiles => profiles.Count > 0,
        "At least one export profile must be configured under ExportProfiles.")
    .ValidateOnStart();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error/server-error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseSession();
app.UseStatusCodePagesWithReExecute("/not-found");
app.UseSecurityHeaders();
app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    // Remove server header
    context.Response.Headers.Remove("Server");

    // Basic hardening headers
    context.Response.Headers.XFrameOptions = "DENY";
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] =
        "geolocation=(), microphone=(), camera=(), browsing-topics=()";

    await next();
});

app.UseCookiePolicy();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
