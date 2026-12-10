using BowRiver.Web.Catalog;
using BowRiver.Web.Localization;
using BowRiver.Web.Seo;
using BowRiver.Web.Work;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace BowRiver.Web.Infrastructure;

public static class SitePipeline
{
    public static WebApplication UseSitePipeline(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.UseForwardedHeaders();
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/errors/500");
        }

        app.UseStatusCodePagesWithReExecute("/errors/{0}");
        app.UseSecurityHeaders();

        // Health probes reach the container directly over HTTP, so they are never redirected.
        app.UseWhen(
            context => !context.Request.Path.StartsWithSegments("/healthz", StringComparison.OrdinalIgnoreCase),
            branch => branch.UseHttpsRedirection());

        app.UseRequestLocalization();
        app.UseStaticFiles(new StaticFileOptions
        {
            OnPrepareResponse = context =>
                context.Context.Response.Headers.CacheControl = StaticFileCaching.CacheControlFor(context.Context.Request.Query),
        });
        app.UseRouting();
        app.UseRateLimiter();

        // Liveness checks only the process; readiness is where external dependency checks go, so an
        // outage of a dependency never causes a restart loop.
        app.MapHealthChecks("/healthz/live", new HealthCheckOptions { Predicate = _ => false });
        app.MapHealthChecks("/healthz/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });

        app.MapSiteEndpoints();
        app.MapRazorPages();
        return app;
    }

    private static void MapSiteEndpoints(this WebApplication app)
    {
        // Only the bare root redirects; culture-prefixed URLs are never redirected based on headers.
        app.MapGet("/", (HttpContext context) =>
        {
            var culture = InitialCultureSelector.Select(
                context.Request.Cookies[CultureSwitch.CookieName],
                context.Request.Headers.AcceptLanguage.ToString());
            context.Response.Headers.Vary = "Accept-Language, Cookie";
            return Results.Redirect(CulturePath.Build(culture, "/"));
        });

        // Language selector target: remembers the choice and returns to the same page in that language.
        app.MapGet("/culture/{segment}", (string segment, string? returnUrl, HttpContext context) =>
        {
            if (CultureCatalog.FindBySegment(segment) is not { } culture)
            {
                return Results.NotFound();
            }

            context.Response.Cookies.Append(CultureSwitch.CookieName, culture.Name, new CookieOptions
            {
                Path = "/",
                MaxAge = TimeSpan.FromDays(365),
                HttpOnly = true,
                Secure = context.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                IsEssential = true,
            });
            return Results.LocalRedirect(CultureSwitch.BuildReturnUrl(returnUrl, culture));
        });

        app.MapGet("/sitemap.xml", (SiteUrls urls, IWorkCatalog work) =>
            Results.Text(Sitemap.Build(PublicPages.All.Concat(work.PublicPages()), urls), "application/xml; charset=utf-8"));

        app.MapGet("/robots.txt", (SiteUrls urls, IOptions<SiteOptions> site) =>
            Results.Text(Robots.Build(site.Value.AllowIndexing, urls), "text/plain; charset=utf-8"));
    }
}
