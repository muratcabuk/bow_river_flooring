using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace BowRiver.Web.Seo;

/// <summary>The main menu entry a page belongs to, used for <c>aria-current</c>.</summary>
public enum NavSection
{
    None,
    Home,
    Flooring,
    Interior,
    StairCarpet,
    OurWork,
    About,
}

/// <summary>Per-page head content. Each Razor page sets it; the root layout renders it.</summary>
public sealed class PageMeta
{
    /// <summary>The page part of the title; the layout appends the brand.</summary>
    public required string Title { get; init; }

    /// <summary>140–160 characters, specific to the page.</summary>
    public required string Description { get; init; }

    public NavSection Section { get; init; } = NavSection.None;

    /// <summary>Open Graph image under wwwroot, for example <c>img/photos/hall-oak-1440.webp</c>.</summary>
    public string OgImage { get; init; } = "img/photos/plank-dining-1440.webp";

    /// <summary>Error pages are never indexed and carry no canonical or alternates.</summary>
    public bool Indexable { get; init; } = true;
}

public static class PageMetaViewDataExtensions
{
    private const string Key = "BowRiver.PageMeta";

    public static void SetPageMeta(this ViewDataDictionary viewData, PageMeta meta)
    {
        ArgumentNullException.ThrowIfNull(viewData);
        viewData[Key] = meta;
    }

    public static PageMeta GetPageMeta(this ViewDataDictionary viewData)
    {
        ArgumentNullException.ThrowIfNull(viewData);
        return viewData[Key] as PageMeta
               ?? throw new InvalidOperationException("Every page must call ViewData.SetPageMeta(...) before the layout renders.");
    }
}
