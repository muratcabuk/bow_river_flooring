using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace BowRiver.Web.UiTests;

public enum Device
{
    Desktop,
    Mobile,
}

/// <summary>
/// One browser context per test, with reduced motion. A trace is always recorded and, together with a
/// full-page screenshot, kept only when the test fails (TestResults/ui-artifacts).
/// </summary>
public abstract class BrowserTest(SiteServer server) : IAsyncLifetime
{
    private static readonly string ArtifactDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "TestResults", "ui-artifacts");

    private IBrowserContext? _context;

    protected SiteServer Server { get; } = server;

    protected IPage Page { get; private set; } = default!;

    protected virtual Device Device => Device.Desktop;

    /// <summary>
    /// Most tests start with the cookie banner already answered ("No thanks"), so it never covers what
    /// they click. The banner tests turn this off.
    /// </summary>
    protected virtual bool AnswerCookieBanner => true;

    /// <summary>Paths of the Google tag requests the page made; they are answered locally, never sent.</summary>
    protected List<string> GoogleTagRequests { get; } = [];

    public async ValueTask InitializeAsync()
    {
        var options = Device == Device.Mobile
            ? new BrowserNewContextOptions { ViewportSize = new() { Width = 390, Height = 844 }, IsMobile = true, HasTouch = true, DeviceScaleFactor = 2 }
            : new BrowserNewContextOptions { ViewportSize = new() { Width = 1440, Height = 900 } };
        options.ReducedMotion = ReducedMotion.Reduce;
        options.BaseURL = Server.BaseUrl;

        _context = await Server.Browser.NewContextAsync(options);

        // Tests never reach Google: the tag is answered with an empty script and only recorded.
        await _context.RouteAsync("https://*.googletagmanager.com/**", async route =>
        {
            GoogleTagRequests.Add(new Uri(route.Request.Url).PathAndQuery);
            await route.FulfillAsync(new() { Status = 200, ContentType = "text/javascript", Body = string.Empty });
        });
        if (AnswerCookieBanner)
        {
            await _context.AddCookiesAsync([new Cookie { Name = "consent", Value = "denied", Url = Server.BaseUrl }]);
        }

        await _context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true });
        Page = await _context.NewPageAsync();
        Page.SetDefaultTimeout(10_000);
    }

    public async ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        if (_context is null)
        {
            return;
        }

        var failed = TestContext.Current.TestState?.Result == TestResult.Failed;
        if (failed)
        {
            Directory.CreateDirectory(ArtifactDir);
            var name = string.Concat((TestContext.Current.Test?.TestDisplayName ?? "test").Select(c => char.IsLetterOrDigit(c) ? c : '_'));
            await Page.ScreenshotAsync(new() { Path = Path.Combine(ArtifactDir, name + ".png"), FullPage = true });
            await _context.Tracing.StopAsync(new() { Path = Path.Combine(ArtifactDir, name + ".zip") });
        }
        else
        {
            await _context.Tracing.StopAsync();
        }

        await _context.DisposeAsync();
    }

    protected async Task<IResponse> GoAsync(string path)
    {
        var response = await Page.GotoAsync(path);
        response.ShouldNotBeNull();
        response.Ok.ShouldBeTrue($"{path} returned {response.Status}");
        return response;
    }

    /// <summary>
    /// Waits until the page URL ends with the given path, for example <c>**/en-ca/flooring</c>.
    /// A web-first assertion polls the URL. WaitForURLAsync was flaky here: when the click's navigation
    /// had already committed, it only waited for a load-state event that had fired a moment earlier,
    /// and timed out on a page that was fully loaded (spec 005). Checks after this call use locators,
    /// which wait for their own elements.
    /// </summary>
    protected Task WaitForPageAsync(string urlGlob)
    {
        var path = urlGlob.StartsWith("**", StringComparison.Ordinal) ? urlGlob[2..] : urlGlob;
        return Assertions.Expect(Page).ToHaveURLAsync(
            new Regex(Regex.Escape(path) + "$"),
            new() { Timeout = 10_000 });
    }

    /// <summary>Runs axe with the WCAG 2.2 AA rule set and fails with a readable list of violations.</summary>
    protected async Task AssertAccessibleAsync()
    {
        var result = await Page.RunAxe(new AxeRunOptions
        {
            RunOnly = new RunOnlyOptions { Type = "tag", Values = ["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"] },
        });

        var summary = string.Join(Environment.NewLine, result.Violations.Select(v =>
            $"{v.Id} ({v.Impact}): {v.Help} -> {string.Join(", ", v.Nodes.Select(n => string.Join(" ", n.Target)))}"));
        result.Violations.ShouldBeEmpty(summary);
    }
}
