using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BowRiver.Web.TagHelpers;

/// <summary>
/// Inlines a decorative icon: <c>&lt;icon name="phone" /&gt;</c> for Lucide or
/// <c>&lt;icon brand="facebook" /&gt;</c> for Simple Icons brand marks.
/// </summary>
[HtmlTargetElement("icon", TagStructure = TagStructure.WithoutEndTag)]
public sealed class IconTagHelper(SvgIcons icons) : TagHelper
{
    public string? Name { get; set; }

    public string? Brand { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        var svg = (Name, Brand) switch
        {
            ({ } name, null) => icons.Lucide(name),
            (null, { } brand) => icons.Brand(brand),
            _ => throw new InvalidOperationException("<icon> needs exactly one of name or brand."),
        };

        output.TagName = null;
        output.Content.SetHtmlContent(svg);
    }
}
