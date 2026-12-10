using BowRiver.Web.Seo;

namespace BowRiver.Web.Catalog;

/// <summary>A material or finish inside a main category.</summary>
/// <param name="Anchor">Section id on the listing page; ASCII slug (<c>a-z</c>, <c>0-9</c>, <c>-</c>).</param>
/// <param name="TileName">Short name on the material tile.</param>
/// <param name="ListName">Longer name in the home page lists.</param>
/// <param name="Descriptor">One word shown on the tile, for example "Soft".</param>
/// <param name="Swatch">The drawn swatch modifier, matching a <c>.mat--{swatch}</c> class.</param>
/// <param name="DetailPage">The Razor page with the long description, if the item has one.</param>
public sealed record CatalogItem(
    string Anchor,
    string TileName,
    string ListName,
    string Descriptor,
    string Swatch,
    string? DetailPage = null);

/// <summary>A main category with its own listing page.</summary>
public sealed record CatalogCategory(string Name, string Page, IReadOnlyList<CatalogItem> Items);

/// <summary>
/// The site's categories and materials. Material tiles, the home page lists and the sitemap are
/// generated from here, so a new material shows up in every place at once.
/// </summary>
public static class SiteCatalog
{
    public static readonly CatalogCategory Flooring = new("Flooring", "/Flooring/Index",
    [
        new("hardwood", "Hardwood", "Hardwood & engineered", "Natural", "hardwood", "/Flooring/Hardwood"),
        new("laminate", "Laminate", "Laminate", "Hard-wearing", "laminate", "/Flooring/Laminate"),
        new("vinyl", "Vinyl", "Vinyl", "Waterproof", "vinyl", "/Flooring/Vinyl"),
        new("lvp-lvt", "LVP & LVT", "LVP & LVT", "Lifelike", "lvp", "/Flooring/LvpLvt"),
        new("tile", "Tile", "Porcelain & ceramic tile", "Stone-hard", "tile", "/Flooring/Tile"),
    ]);

    public static readonly CatalogCategory Interior = new("Interior", "/Interior/Index",
    [
        new("panelling", "Wall panelling", "Wall panelling", "Walls", "panelling", "/Interior/WallPanelling"),
        new("baseboards", "Baseboards", "Baseboards & mouldings", "Trim", "moulding", "/Interior/Baseboards"),
        new("carpet", "Carpet", "Carpet & stair runners", "Soft", "carpet", "/Interior/Carpet"),
        new("rugs", "Area rugs", "Area rugs & runners", "Soft", "rug", "/Interior/AreaRugs"),
    ]);

    public static IReadOnlyList<CatalogCategory> All { get; } = [Flooring, Interior];
}

/// <summary>Every indexable page, with the date its content last changed. Feeds sitemap.xml.</summary>
public static class PublicPages
{
    private static readonly DateTimeOffset FirstRelease = new(2026, 12, 9, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset SecondRelease = new(2026, 12, 10, 0, 0, 0, TimeSpan.Zero);

    public static IReadOnlyList<PublicPage> All { get; } =
    [
        new("/", FirstRelease),
        new("/flooring", FirstRelease),
        new("/flooring/hardwood", SecondRelease),
        new("/flooring/laminate", SecondRelease),
        new("/flooring/vinyl", SecondRelease),
        new("/flooring/lvp-lvt", SecondRelease),
        new("/flooring/tile", SecondRelease),
        new("/interior", FirstRelease),
        new("/interior/wall-panelling", FirstRelease),
        new("/interior/baseboards", SecondRelease),
        new("/interior/carpet", SecondRelease),
        new("/interior/area-rugs", SecondRelease),
        new("/about", FirstRelease),
        new("/book-a-measure", SecondRelease),
        new("/privacy", SecondRelease),
        new("/faq/choosing", SecondRelease),
        new("/faq/installation", SecondRelease),
    ];
}
