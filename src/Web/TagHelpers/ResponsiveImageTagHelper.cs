using System.Globalization;
using Microsoft.AspNetCore.Mvc.Razor.Infrastructure;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BowRiver.Web.TagHelpers;

/// <summary>
/// Renders a responsive WebP photo from <c>wwwroot/img/photos/{name}-{width}.webp</c> with a
/// fingerprinted <c>src</c> and <c>srcset</c>. Lazy by default; <c>priority</c> marks the first
/// hero image as eager and high priority. Other attributes (class) pass through.
/// </summary>
[HtmlTargetElement("responsive-img", TagStructure = TagStructure.WithoutEndTag)]
public sealed class ResponsiveImageTagHelper(IFileVersionProvider versions) : TagHelper
{
    [ViewContext, HtmlAttributeNotBound]
    public ViewContext ViewContext { get; set; } = default!;

    /// <summary>File stem, for example <c>plank-dining</c>.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Available widths, space-separated, for example <c>480 960 1440</c>.</summary>
    public string Widths { get; set; } = "480 960 1440";

    /// <summary>The width used for <c>src</c>; defaults to the largest available.</summary>
    public int? SrcWidth { get; set; }

    /// <summary>Intrinsic width of the <c>src</c> file (prevents layout shift).</summary>
    public int Width { get; set; }

    public int Height { get; set; }

    public string Sizes { get; set; } = "100vw";

    /// <summary>Required. Use an empty string only for decorative images.</summary>
    public string? Alt { get; set; }

    public bool Priority { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        if (Alt is null)
        {
            throw new InvalidOperationException($"<responsive-img name=\"{Name}\"> needs alt text.");
        }

        var widths = SrcSet.ParseWidths(Widths);
        var pathBase = ViewContext.HttpContext.Request.PathBase;
        string Version(string path) => versions.AddFileVersionToPath(pathBase, path);

        output.TagName = "img";
        output.TagMode = TagMode.SelfClosing;
        output.Attributes.SetAttribute("src", Version(SrcSet.PhotoPath(Name, SrcWidth ?? widths[^1])));
        output.Attributes.SetAttribute("srcset", SrcSet.Build(Name, widths, Version));
        output.Attributes.SetAttribute("sizes", Sizes);
        output.Attributes.SetAttribute("width", Width.ToString(CultureInfo.InvariantCulture));
        output.Attributes.SetAttribute("height", Height.ToString(CultureInfo.InvariantCulture));
        if (Priority)
        {
            output.Attributes.SetAttribute("fetchpriority", "high");
        }

        output.Attributes.SetAttribute("loading", Priority ? "eager" : "lazy");
        output.Attributes.SetAttribute("decoding", "async");
        output.Attributes.SetAttribute("alt", Alt);
    }
}

public static class SrcSet
{
    public static string PhotoPath(string name, int width) =>
        string.Create(CultureInfo.InvariantCulture, $"/img/photos/{name}-{width}.webp");

    public static IReadOnlyList<int> ParseWidths(string widths)
    {
        ArgumentNullException.ThrowIfNull(widths);
        var parsed = widths
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(w => int.Parse(w, NumberStyles.None, CultureInfo.InvariantCulture))
            .Order()
            .ToArray();
        return parsed.Length > 0 ? parsed : throw new ArgumentException("At least one width is required.", nameof(widths));
    }

    public static string Build(string name, IEnumerable<int> widths, Func<string, string> version)
    {
        ArgumentNullException.ThrowIfNull(version);
        return string.Join(", ", widths.Select(w =>
            string.Create(CultureInfo.InvariantCulture, $"{version(PhotoPath(name, w))} {w}w")));
    }
}
