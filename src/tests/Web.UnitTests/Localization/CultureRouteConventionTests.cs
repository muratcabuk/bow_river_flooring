using BowRiver.Web.Localization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace BowRiver.Web.UnitTests.Localization;

public sealed class CultureRouteConventionTests
{
    [Theory]
    [InlineData("Flooring", "flooring")]
    [InlineData("Interior/WallPanelling", "interior/wall-panelling")]
    [InlineData("About", "about")]
    [InlineData("errors/{code:int}", "errors/{code:int}")]
    [InlineData("", "")]
    public void ToKebabPath_turns_page_names_into_ascii_slugs(string template, string expected) =>
        CultureRouteConvention.ToKebabPath(template).ShouldBe(expected);

    [Fact]
    public void Apply_prefixes_the_culture_and_drops_the_index_alias()
    {
        var model = new PageRouteModel("/Flooring/Index.cshtml", "/Flooring/Index");
        model.Selectors.Add(Selector("Flooring/Index"));
        model.Selectors.Add(Selector("Flooring", suppressLinks: true));

        new CultureRouteConvention().Apply(model);

        model.Selectors.Count.ShouldBe(1);
        var route = model.Selectors[0].AttributeRouteModel!;
        route.Template.ShouldBe("{culture:siteculture}/flooring");
        route.SuppressLinkGeneration.ShouldBeFalse();
    }

    [Fact]
    public void Apply_leaves_error_pages_unprefixed()
    {
        var model = new PageRouteModel("/Errors/Status.cshtml", "/Errors/Status");
        model.Selectors.Add(Selector("/errors/{code:int}"));

        new CultureRouteConvention().Apply(model);

        model.Selectors[0].AttributeRouteModel!.Template.ShouldBe("/errors/{code:int}");
    }

    private static SelectorModel Selector(string template, bool suppressLinks = false) => new()
    {
        AttributeRouteModel = new AttributeRouteModel { Template = template, SuppressLinkGeneration = suppressLinks },
    };
}
