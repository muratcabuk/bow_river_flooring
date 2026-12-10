using BowRiver.Web.Company;
using BowRiver.Web.Localization;
using BowRiver.Web.Seo;
using BowRiver.Web.TagHelpers;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;

namespace BowRiver.Web.Infrastructure;

public static class SiteServices
{
    public static WebApplicationBuilder AddSiteServices(this WebApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        var services = builder.Services;

        services.AddOptions<CompanyOptions>().BindConfiguration(CompanyOptions.Section).ValidateDataAnnotations().ValidateOnStart();
        services.AddOptions<SiteOptions>().BindConfiguration(SiteOptions.Section).ValidateDataAnnotations().ValidateOnStart();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<SiteUrls>();
        services.AddSingleton<SiteShell>();
        services.AddSingleton<SvgIcons>();

        services.AddRouting(options =>
        {
            options.LowercaseUrls = true;
            options.ConstraintMap[SiteCultureRouteConstraint.Name] = typeof(SiteCultureRouteConstraint);
        });
        services.AddRazorPages(options => options.Conventions.Add(new CultureRouteConvention()));

        services.Configure<RequestLocalizationOptions>(options =>
        {
            var cultures = CultureCatalog.All.Select(CultureCatalog.GetCultureInfo).ToList();
            options.DefaultRequestCulture = new RequestCulture(CultureCatalog.GetCultureInfo(CultureCatalog.Default));
            options.SupportedCultures = cultures;
            options.SupportedUICultures = cultures;
            options.FallBackToParentCultures = false;
            options.FallBackToParentUICultures = false;
            options.RequestCultureProviders = [new RouteSegmentCultureProvider()];
        });

        // Azure Container Apps terminates TLS at its ingress; trust its forwarded scheme and client IP.
        // The proxy address is not fixed, so the known-proxy lists are cleared.
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });

        services.AddHealthChecks();
        services.AddSiteSecurityHeaders();
        return builder;
    }

    private static void AddSiteSecurityHeaders(this IServiceCollection services) =>
        services.AddSecurityHeaderPolicies().SetDefaultPolicy(policy => policy
            .AddDefaultSecurityHeaders()
            .AddContentSecurityPolicy(csp =>
            {
                // script-src stays 'self'. Google Analytics and Microsoft Clarity origins are added only
                // together with the consent banner (a later spec).
                csp.AddDefaultSrc().Self();
                csp.AddScriptSrc().Self();
                csp.AddStyleSrc().Self();
                csp.AddImgSrc().Self();
                csp.AddFontSrc().Self();
                csp.AddConnectSrc().Self();
                csp.AddManifestSrc().Self();
                csp.AddObjectSrc().None();
                csp.AddBaseUri().Self();
                csp.AddFormAction().Self();
                csp.AddFrameAncestors().None();
            })
            .AddPermissionsPolicyWithDefaultSecureDirectives());
}
