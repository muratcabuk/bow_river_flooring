using BowRiver.Web.Catalog;
using BowRiver.Web.Company;
using BowRiver.Web.Infrastructure;
using BowRiver.Web.Seo;

namespace BowRiver.Web.ViewModels;

public sealed record HeaderModel(SiteShellModel Shell, NavSection Section, CompanyOptions Company);

public sealed record FooterModel(SiteShellModel Shell, CompanyOptions Company);

public sealed record ThemeSwitchModel(string GroupName, string IdPrefix, string? LabelledBy, Theming.ThemePreference Selected, string CssClass);

/// <summary>A link in a breadcrumb trail; the last crumb (the current page) has no page.</summary>
public sealed record Crumb(string Label, string? Page = null, bool IsHome = false);

/// <summary>A photo from wwwroot/img/photos with its intrinsic size and alt text.</summary>
public sealed record Photo(string Name, int Width, int Height, string Alt, string Widths = "480 960 1440", int? SrcWidth = null);

/// <summary>Header of a category listing page: copy, generated material tiles and a photo.</summary>
public sealed record CategoryHeroModel(
    CatalogCategory Category,
    string Ground,
    string Title,
    string Lead,
    string JumpLabel,
    Photo Photo);

/// <summary>Full-bleed photo hero of a detail page with the material name set large.</summary>
/// <param name="ShowFloor">Anchors the photo to its lower part, so a floor stays in view when the hero crops it.</param>
public sealed record DetailHeroModel(
    IReadOnlyList<Crumb> Crumbs,
    string Eyebrow,
    string Title,
    string Lead,
    Photo Photo,
    bool ShowFloor = false);

public sealed record Fact(string Term, string Value);

public sealed record FactStripModel(string Label, IReadOnlyList<Fact> Facts);

public sealed record Tip(string Title, string Text);

public sealed record TipsModel(string Heading, IReadOnlyList<Tip> Tips);

public sealed record QuestionAnswer(string Question, string Answer);

public sealed record DetailFaqModel(string Id, string Eyebrow, string Heading, string CallLabel, IReadOnlyList<QuestionAnswer> Items);

/// <summary>The band at the bottom of a listing page that points to the other main category.</summary>
public sealed record CrossCategoryModel(string Id, string Ground, string Eyebrow, string Title, string Text, string LinkLabel, string Page);
