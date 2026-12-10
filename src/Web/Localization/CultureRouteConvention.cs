using System.Text;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace BowRiver.Web.Localization;

/// <summary>
/// Puts every public Razor page under the culture prefix and turns file names into kebab-case URL
/// slugs: <c>Pages/Interior/WallPanelling.cshtml</c> becomes <c>/{culture}/interior/wall-panelling</c>.
/// The duplicate <c>.../Index</c> routes Razor Pages adds are removed, so each page has one URL.
/// </summary>
public sealed class CultureRouteConvention : IPageRouteModelConvention
{
    public const string RouteKey = "culture";

    public void Apply(PageRouteModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        if (model.ViewEnginePath.StartsWith("/Errors/", StringComparison.Ordinal))
        {
            return;
        }

        for (var i = model.Selectors.Count - 1; i >= 0; i--)
        {
            var route = model.Selectors[i].AttributeRouteModel;
            if (route is null)
            {
                continue;
            }

            var template = route.Template ?? string.Empty;
            if (IsIndexAlias(template))
            {
                model.Selectors.RemoveAt(i);
                continue;
            }

            // Razor Pages generates links to an Index page through its ".../Index" route, which is
            // removed above, so the remaining route must take over link generation.
            route.SuppressLinkGeneration = false;
            route.Template = AttributeRouteModel.CombineTemplates(
                $"{{{RouteKey}:{SiteCultureRouteConstraint.Name}}}", ToKebabPath(template));
        }
    }

    private static bool IsIndexAlias(string template) =>
        template.Equals("Index", StringComparison.Ordinal)
        || template.EndsWith("/Index", StringComparison.Ordinal);

    /// <summary>Converts each literal segment from PascalCase to lower-case kebab-case (ASCII only).</summary>
    public static string ToKebabPath(string template)
    {
        if (string.IsNullOrEmpty(template))
        {
            return template;
        }

        var segments = template.Split('/');
        for (var i = 0; i < segments.Length; i++)
        {
            if (!segments[i].Contains('{', StringComparison.Ordinal))
            {
                segments[i] = ToKebab(segments[i]);
            }
        }

        return string.Join('/', segments);
    }

    private static string ToKebab(string segment)
    {
        var builder = new StringBuilder(segment.Length + 4);
        for (var i = 0; i < segment.Length; i++)
        {
            var c = segment[i];
            if (char.IsAsciiLetterUpper(c))
            {
                if (i > 0 && segment[i - 1] != '-')
                {
                    builder.Append('-');
                }

                builder.Append(char.ToLowerInvariant(c));
            }
            else
            {
                builder.Append(c);
            }
        }

        return builder.ToString();
    }
}
