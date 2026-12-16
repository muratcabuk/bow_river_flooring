using System.Net;
using BowRiver.Web.Requests;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shouldly;

namespace BowRiver.Web.IntegrationTests;

/// <summary>The "Book a free measure" form (spec 008), with the email sender replaced by a recorder.</summary>
public sealed class MeasureRequestTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private const string FormPath = "/en-ca/book-a-measure";

    private sealed class RecordingSender : IMeasureRequestSender
    {
        public List<MeasureRequest> Sent { get; } = [];

        /// <summary>Simulates a mail server that refuses the message.</summary>
        public bool Fails { get; init; }

        public Task SendAsync(MeasureRequest request, CancellationToken cancellationToken)
        {
            if (Fails)
            {
                throw new InvalidOperationException("The test mail server refused the message.");
            }

            Sent.Add(request);
            return Task.CompletedTask;
        }
    }

    /// <summary>A fresh host per test, so rate limits and recorded requests never leak between tests.</summary>
    private (HttpClient Client, RecordingSender Sender) CreateClient(int minimumFillSeconds = 0, int permitLimit = 5, bool failingSender = false)
    {
        var sender = new RecordingSender { Fails = failingSender };
        var host = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("MeasureRequest:MinimumFillSeconds", minimumFillSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture));
            builder.UseSetting("MeasureRequest:PermitLimit", permitLimit.ToString(System.Globalization.CultureInfo.InvariantCulture));
            builder.ConfigureTestServices(services => services.AddSingleton<IMeasureRequestSender>(sender));
        });
        var client = host.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri(SiteFactory.HttpsBase),
            HandleCookies = true,
        });
        return (client, sender);
    }

    /// <summary>Loads the form and returns its hidden fields (anti-forgery token and stamp).</summary>
    private static async Task<Dictionary<string, string>> LoadHiddenFieldsAsync(HttpClient client)
    {
        using var response = await client.GetAsync(FormPath, TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var doc = await SiteFactory.ParseAsync(response);
        return doc.QuerySelectorAll("form input[type=hidden]")
            .ToDictionary(input => input.GetAttribute("name")!, input => input.GetAttribute("value") ?? "");
    }

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, Dictionary<string, string> hidden, params (string Name, string Value)[] fields)
    {
        var body = hidden.Select(pair => new KeyValuePair<string, string>(pair.Key, pair.Value))
            .Concat(fields.Select(field => new KeyValuePair<string, string>(field.Name, field.Value)));
        using var content = new FormUrlEncodedContent(body);
        return await client.PostAsync(FormPath, content, TestContext.Current.CancellationToken);
    }

    private static readonly (string, string)[] ValidFields =
    [
        ("Input.Name", "Test Person"),
        ("Input.Phone", "(403) 555-0100"),
        ("Input.ContactMethod", "Text"),
        ("Input.Area", "Bowness"),
        ("Input.Interests", "carpet"),
        ("Input.Interests", "lvp-lvt"),
        ("Input.CallTime", "Evening"),
    ];

    [Fact]
    public async Task The_form_lists_every_catalog_material_and_links_the_privacy_notice()
    {
        var (client, _) = CreateClient();
        using var response = await client.GetAsync(FormPath, TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(response);

        doc.QuerySelectorAll("input[name='Input.Interests']").Select(i => i.GetAttribute("value"))
            .ShouldBe(MeasureInterests.All.Select(choice => choice.Value));
        doc.QuerySelector("form[method=post] input[name=__RequestVerificationToken]").ShouldNotBeNull();
        doc.QuerySelector("form a[href='/en-ca/privacy']").ShouldNotBeNull();
    }

    [Fact]
    public async Task A_valid_request_is_sent_once_and_redirects_to_the_thank_you_message()
    {
        var (client, sender) = CreateClient();
        var hidden = await LoadHiddenFieldsAsync(client);

        using var response = await PostAsync(client, hidden, ValidFields);

        response.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        response.Headers.Location!.OriginalString.ShouldBe("/en-ca/book-a-measure?sent=true");
        var request = sender.Sent.ShouldHaveSingleItem();
        request.Name.ShouldBe("Test Person");
        request.ContactMethod.ShouldBe(ContactMethod.Text);
        request.Interests.ShouldBe(["LVP & LVT", "Carpet"]);
        request.CallTime.ShouldBe(CallTime.Evening);

        using var thanks = await client.GetAsync(response.Headers.Location, TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(thanks);
        doc.QuerySelector("[role=status] h2")!.TextContent.ShouldBe("Thanks, we've got your request.");
        doc.QuerySelector("form[method=post]").ShouldBeNull();
    }

    [Fact]
    public async Task A_request_that_cannot_be_sent_is_never_reported_as_sent()
    {
        var (client, _) = CreateClient(failingSender: true);
        var hidden = await LoadHiddenFieldsAsync(client);

        using var response = await PostAsync(client, hidden, ValidFields);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var doc = await SiteFactory.ParseAsync(response);
        doc.Title.ShouldStartWith("Error: ");
        var notice = doc.QuerySelector("[data-testid=send-failed]").ShouldNotBeNull();
        notice.GetAttribute("role").ShouldBe("alert");
        notice.QuerySelector("a[href^='tel:']").ShouldNotBeNull();
        doc.QuerySelector("[role=status]").ShouldBeNull();
        doc.QuerySelector("#Input_Name")!.GetAttribute("value").ShouldBe("Test Person");
        doc.QuerySelector("form[method=post]").ShouldNotBeNull();
    }

    [Fact]
    public void Requests_are_sent_by_smtp_only_when_the_client_secret_is_set()
    {
        using var withoutSecret = factory.WithWebHostBuilder(builder => builder.UseSetting("Smtp:ClientSecret", ""));
        withoutSecret.Services.GetRequiredService<IMeasureRequestSender>().ShouldBeOfType<NotConfiguredMeasureRequestSender>();

        using var withSecret = factory.WithWebHostBuilder(builder => builder
            .UseSetting("Smtp:ClientSecret", "from-a-container-secret")
            .UseSetting("Smtp:TenantId", "5d3f2c1b-0a9e-4b8c-9d7e-6f5a4b3c2d1e")
            .UseSetting("Smtp:ClientId", "1a2b3c4d-5e6f-4a8b-9c0d-1e2f3a4b5c6d"));
        withSecret.Services.GetRequiredService<IMeasureRequestSender>().ShouldBeOfType<SmtpMeasureRequestSender>();
    }

    [Fact]
    public void A_client_secret_without_the_ids_stops_the_app_at_startup()
    {
        using var withoutIds = factory.WithWebHostBuilder(builder => builder
            .UseSetting("Smtp:ClientSecret", "from-a-container-secret")
            .UseSetting("Smtp:TenantId", "")
            .UseSetting("Smtp:ClientId", ""));

        Should.Throw<OptionsValidationException>(() => withoutIds.CreateClient());
    }

    [Fact]
    public async Task An_invalid_request_shows_every_error_keeps_the_values_and_sends_nothing()
    {
        var (client, sender) = CreateClient();
        var hidden = await LoadHiddenFieldsAsync(client);

        using var response = await PostAsync(client, hidden, ("Input.Phone", "403 555 0100"), ("Input.ContactMethod", "Email"));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        sender.Sent.ShouldBeEmpty();
        var doc = await SiteFactory.ParseAsync(response);
        doc.Title.ShouldStartWith("Error: ");
        doc.QuerySelectorAll(".error-summary a").Select(a => a.GetAttribute("href"))
            .ShouldBe(["#Input_Name", "#Input_Email", "#Input_Area", "#interest-0"]);
        doc.QuerySelector("#Input_Phone")!.GetAttribute("value").ShouldBe("403 555 0100");
        doc.QuerySelector("#Input_Name")!.GetAttribute("aria-invalid").ShouldBe("true");
        doc.QuerySelector("#contact-email")!.HasAttribute("checked").ShouldBeTrue();
    }

    [Fact]
    public async Task A_post_without_the_anti_forgery_token_is_rejected()
    {
        var (client, sender) = CreateClient();

        using var response = await PostAsync(client, [], ValidFields);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        sender.Sent.ShouldBeEmpty();
    }

    [Fact]
    public async Task A_filled_honeypot_looks_sent_but_is_not()
    {
        var (client, sender) = CreateClient();
        var hidden = await LoadHiddenFieldsAsync(client);

        using var response = await PostAsync(client, hidden, [.. ValidFields, ("Input.Website", "https://spam.example")]);

        response.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        sender.Sent.ShouldBeEmpty();
    }

    [Fact]
    public async Task A_form_sent_faster_than_a_person_could_type_looks_sent_but_is_not()
    {
        var (client, sender) = CreateClient(minimumFillSeconds: 60);
        var hidden = await LoadHiddenFieldsAsync(client);

        using var response = await PostAsync(client, hidden, ValidFields);

        response.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        sender.Sent.ShouldBeEmpty();
    }

    [Fact]
    public async Task Posts_over_the_limit_are_refused_but_the_page_still_loads()
    {
        var (client, sender) = CreateClient(permitLimit: 2);
        var hidden = await LoadHiddenFieldsAsync(client);

        (await PostAsync(client, hidden, ValidFields)).StatusCode.ShouldBe(HttpStatusCode.Redirect);
        (await PostAsync(client, hidden, ValidFields)).StatusCode.ShouldBe(HttpStatusCode.Redirect);
        (await PostAsync(client, hidden, ValidFields)).StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);

        sender.Sent.Count.ShouldBe(2);
        (await client.GetAsync(FormPath, TestContext.Current.CancellationToken)).StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task The_home_page_and_the_footer_link_to_the_form()
    {
        var (client, _) = CreateClient();
        using var response = await client.GetAsync("/en-ca/", TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(response);

        doc.QuerySelector("main a[href='/en-ca/book-a-measure']").ShouldNotBeNull();
        doc.QuerySelector("footer a[href='/en-ca/book-a-measure']").ShouldNotBeNull();
        doc.QuerySelector("footer a[href='/en-ca/privacy']").ShouldNotBeNull();
    }
}
