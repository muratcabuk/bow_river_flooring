using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace BowRiver.Web.TagHelpers;

/// <summary>
/// Loads icon SVGs that the frontend build copies into wwwroot/lib/icons and prepares them for inlining.
/// Inlined icons inherit <c>currentColor</c> and need no extra requests.
/// </summary>
public sealed partial class SvgIcons(IWebHostEnvironment environment)
{
    private readonly ConcurrentDictionary<string, string> _cache = new(StringComparer.Ordinal);

    public string Lucide(string name) => Get("lucide", name, NormaliseLucide);

    public string Brand(string name) => Get("brands", name, NormaliseBrand);

    private string Get(string set, string name, Func<string, string> normalise)
    {
        if (!IconName().IsMatch(name))
        {
            throw new ArgumentException($"Invalid icon name '{name}'.", nameof(name));
        }

        return _cache.GetOrAdd($"{set}/{name}", key =>
        {
            var file = environment.WebRootFileProvider.GetFileInfo($"lib/icons/{key}.svg");
            if (!file.Exists)
            {
                throw new InvalidOperationException(
                    $"Icon '{key}' is missing. Add it to src/Web/scripts/icons.json and run the frontend build.");
            }

            using var stream = file.CreateReadStream();
            using var reader = new StreamReader(stream);
            return normalise(reader.ReadToEnd());
        });
    }

    /// <summary>Strips comments, size and class from a Lucide icon and marks it decorative.</summary>
    public static string NormaliseLucide(string raw)
    {
        ArgumentNullException.ThrowIfNull(raw);
        var svg = Comment().Replace(raw, string.Empty);
        svg = Whitespace().Replace(svg, " ");
        svg = ClassAttribute().Replace(svg, string.Empty, 1);
        svg = svg.Replace(" width=\"24\" height=\"24\"", string.Empty, StringComparison.Ordinal);
        svg = svg.Replace(" xmlns=\"http://www.w3.org/2000/svg\"", string.Empty, StringComparison.Ordinal);
        svg = svg.Replace("> <", "><", StringComparison.Ordinal);
        svg = ReplaceFirst(svg, "<svg ", "<svg aria-hidden=\"true\" focusable=\"false\" class=\"icon\" ");
        return svg.Trim();
    }

    /// <summary>Simple Icons marks are filled shapes; the surrounding link carries the accessible name.</summary>
    public static string NormaliseBrand(string raw)
    {
        ArgumentNullException.ThrowIfNull(raw);
        var svg = Title().Replace(raw, string.Empty);
        svg = svg.Replace(" role=\"img\"", string.Empty, StringComparison.Ordinal);
        svg = svg.Replace(" xmlns=\"http://www.w3.org/2000/svg\"", string.Empty, StringComparison.Ordinal);
        svg = ReplaceFirst(svg, "<svg ", "<svg aria-hidden=\"true\" focusable=\"false\" class=\"icon icon-brand\" fill=\"currentColor\" ");
        return svg.Trim();
    }

    private static string ReplaceFirst(string value, string find, string replacement)
    {
        var index = value.IndexOf(find, StringComparison.Ordinal);
        return index < 0 ? value : string.Concat(value.AsSpan(0, index), replacement, value.AsSpan(index + find.Length));
    }

    [GeneratedRegex("^[a-z0-9-]+$")]
    private static partial Regex IconName();

    [GeneratedRegex("<!--[\\s\\S]*?-->")]
    private static partial Regex Comment();

    [GeneratedRegex("\\s+")]
    private static partial Regex Whitespace();

    [GeneratedRegex(" class=\"[^\"]*\"")]
    private static partial Regex ClassAttribute();

    [GeneratedRegex("<title>[\\s\\S]*?</title>")]
    private static partial Regex Title();
}
