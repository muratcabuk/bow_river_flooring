using BowRiver.Web.Analytics;
using BowRiver.Web.Company;
using BowRiver.Web.Localization;
using BowRiver.Web.Requests;
using BowRiver.Web.Work;
using BowRiver.Web.Seo;
using BowRiver.Web.TagHelpers;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace BowRiver.Web.Infrastructure;

public static class SiteServices
{
    public static WebApplicationBuilder AddSiteServices(this WebApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        var services = builder.Services;

        services.AddOptions<CompanyOptions>().BindConfiguration(CompanyOptions.Section).ValidateDataAnnotations().ValidateOnStart();
        services.AddOptions<SiteOptions>().BindConfiguration(SiteOptions.Section).ValidateDataAnnotations().ValidateOnStart();
        services.AddOptions<AnalyticsOptions>().BindConfiguration(AnalyticsOptions.Section).ValidateDataAnnotations().ValidateOnStart();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<SiteUrls>();
        services.AddSingleton<SiteShell>();
        services.AddSingleton<SvgIcons>();
        services.AddSingleton<IWorkCatalog, WorkCatalog>();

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
        var analytics = builder.Configuration.GetSection(AnalyticsOptions.Section).Get<AnalyticsOptions>() ?? new AnalyticsOptions();
        services.AddSiteSecurityHeaders(analytics.IsEnabled);
        services.AddMeasureRequests();
        return builder;
    }

    /// <summary>The "Book a free measure" form (decision 0004, spec 008).</summary>
    private static void AddMeasureRequests(this IServiceCollection services)
    {
        services.AddOptions<MeasureRequestOptions>().BindConfiguration(MeasureRequestOptions.Section).ValidateDataAnnotations().ValidateOnStart();
        services.AddSingleton<FormStamp>();
        services.AddOptions<SmtpOptions>().BindConfiguration(SmtpOptions.Section).ValidateDataAnnotations().ValidateOnStart();

        services.AddSingleton<ISmtpAccessTokenProvider, MsalSmtpAccessTokenProvider>();

        // The sender is chosen once at startup: SMTP when the client secret is set (production), otherwise
        // requests are accepted without sending. No readiness check for the mail server: an email
        // outage must not take the whole site out of service (spec 012).
        services.AddSingleton<IMeasureRequestSender>(provider =>
            provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<SmtpOptions>>().Value.IsConfigured
                ? ActivatorUtilities.CreateInstance<SmtpMeasureRequestSender>(provider)
                : ActivatorUtilities.CreateInstance<NotConfiguredMeasureRequestSender>(provider));

        // Only form posts are limited, per client address (the forwarded one behind the ingress).
        services.AddRateLimiter(limiter =>
        {
            limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            limiter.AddPolicy(MeasureRequestRateLimit.Policy, context =>
            {
                if (!HttpMethods.IsPost(context.Request.Method))
                {
                    return RateLimitPartition.GetNoLimiter("read");
                }

                var options = context.RequestServices.GetRequiredService<Microsoft.Extensions.Options.IOptions<MeasureRequestOptions>>().Value;
                return RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = options.PermitLimit,
                        Window = TimeSpan.FromMinutes(options.WindowMinutes),
                        QueueLimit = 0,
                    });
            });
        });
    }

    /// <param name="googleTag">
    /// Adds the Google tag origins (spec 013). They are the only exception to <c>'self'</c>, and the tag is
    /// loaded only after the visitor allows it in the cookie banner.
    /// </param>
    private static void AddSiteSecurityHeaders(this IServiceCollection services, bool googleTag) =>
        services.AddSecurityHeaderPolicies().SetDefaultPolicy(policy => policy
            .AddDefaultSecurityHeaders()
            .AddContentSecurityPolicy(csp =>
            {
                csp.AddDefaultSrc().Self();
                var scripts = csp.AddScriptSrc().Self();
                csp.AddStyleSrc().Self();
                var images = csp.AddImgSrc().Self();
                csp.AddFontSrc().Self();
                var connections = csp.AddConnectSrc().Self();
                if (googleTag)
                {
                    // The hosts Google lists for Tag Manager with Google Analytics 4. www.google.com
                    // receives a copy of each hit (checked against the real container, spec 013).
                    scripts.From("https://*.googletagmanager.com");
                    images.From("https://*.google-analytics.com").From("https://*.googletagmanager.com");
                    connections.From("https://*.google-analytics.com").From("https://*.analytics.google.com")
                        .From("https://*.googletagmanager.com").From("https://www.google.com");
                }

                csp.AddManifestSrc().Self();
                csp.AddObjectSrc().None();
                csp.AddBaseUri().Self();
                csp.AddFormAction().Self();
                csp.AddFrameAncestors().None();
            })
            .AddPermissionsPolicyWithDefaultSecureDirectives());
}
