using BowRiver.Web.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.AddSiteServices();

var app = builder.Build();
app.UseSitePipeline();
app.Run();

/// <summary>Entry point; public so WebApplicationFactory can reference it from the test projects.</summary>
public partial class Program;
