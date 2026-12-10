using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Hosting;
using BowRiver.Web.Work;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;

[assembly: AssemblyFixture(typeof(BowRiver.Web.UiTests.SiteServer))]

namespace BowRiver.Web.UiTests;

/// <summary>
/// Runs the real application on a Kestrel port (a browser cannot reach the in-memory TestServer) and
/// one shared Chromium. Set BASE_URL to test an already running instance instead.
/// </summary>
public sealed class SiteServer : IAsyncLifetime
{
    private WebApplicationFactory<Program>? _baseFactory;
    private WebApplicationFactory<Program>? _factory;
    private IPlaywright? _playwright;

    public string BaseUrl { get; private set; } = string.Empty;

    public IBrowser Browser { get; private set; } = default!;

    public async ValueTask InitializeAsync()
    {
        var external = Environment.GetEnvironmentVariable("BASE_URL");
        if (!string.IsNullOrWhiteSpace(external))
        {
            BaseUrl = external.TrimEnd('/');
        }
        else
        {
            // The measure form treats posts within seconds of loading as bots; tests fill it instantly.
            _baseFactory = new WebApplicationFactory<Program>();
            // "Our work" gets one extra project with a before and after pair, so the slider can be tested.
            _factory = _baseFactory.WithWebHostBuilder(host => host
                .UseSetting("MeasureRequest:MinimumFillSeconds", "0")
                .ConfigureTestServices(services => services.AddSingleton<IWorkCatalog>(new UiTestWorkCatalog())));
            _factory.UseKestrel(0);
            _factory.StartServer();
            var addresses = _factory.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!;
            BaseUrl = addresses.Addresses.First().TrimEnd('/');
        }

        // Installs the Chromium build that matches this Playwright version; a no-op when it is present.
        var exitCode = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        if (exitCode != 0)
        {
            throw new InvalidOperationException($"Playwright browser install failed with exit code {exitCode}.");
        }

        _playwright = await Playwright.CreateAsync();
        Browser = await _playwright.Chromium.LaunchAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (Browser is not null)
        {
            await Browser.DisposeAsync();
        }

        _playwright?.Dispose();
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        if (_baseFactory is not null)
        {
            await _baseFactory.DisposeAsync();
        }
    }
}
