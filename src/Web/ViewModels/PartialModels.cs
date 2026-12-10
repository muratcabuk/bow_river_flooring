using BowRiver.Web.Catalog;
using BowRiver.Web.Company;
using BowRiver.Web.Infrastructure;
using BowRiver.Web.Seo;
using BowRiver.Web.Work;
using Microsoft.AspNetCore.Html;

namespace BowRiver.Web.ViewModels;

public sealed record HeaderModel(SiteShellModel Shell, NavSection Section, CompanyOptions Company);

public sealed record FooterModel(SiteShellModel Shell, CompanyOptions Company);

public sealed record ThemeSwitchModel(string GroupName, string IdPrefix, string? LabelledBy, Theming.ThemePreference Selected, string CssClass);

/// <summary>A link in a breadcrumb trail; the last crumb (the current page) has no page.</summary>
/// <param name="Fragment">Section id on <paramref name="Page"/> (or on the home page for a home crumb), for a crumb that points into a page.</param>
public sealed record Crumb(string Label, string? Page = null, bool IsHome = false, string? Fragment = null);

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
/// <param name="Compact">A lower hero with a smaller title, for text-heavy pages such as the FAQ.</param>
public sealed record DetailHeroModel(
    IReadOnlyList<Crumb> Crumbs,
    string Eyebrow,
    string Title,
    string Lead,
    Photo Photo,
    bool ShowFloor = false,
    bool Compact = false);

public sealed record Fact(string Term, string Value);

public sealed record FactStripModel(string Label, IReadOnlyList<Fact> Facts);

public sealed record Tip(string Title, string Text);

public sealed record TipsModel(string Heading, IReadOnlyList<Tip> Tips);

public sealed record QuestionAnswer(string Question, string Answer);

/// <summary>One FAQ entry. The answer is a Razor template, so it can hold links to other pages.</summary>
/// <param name="Id">Anchor id of the question; ASCII slug.</param>
public sealed record FaqEntry(string Id, string Question, Func<object?, IHtmlContent> Answer);

/// <summary>A group of questions on an FAQ page, with its own heading and anchor.</summary>
public sealed record FaqSectionModel(string Id, string Eyebrow, string Heading, IReadOnlyList<FaqEntry> Items);

/// <summary>The opening of an FAQ page: a short lead and links to its question groups.</summary>
public sealed record FaqIntroModel(string Lead, IReadOnlyList<FaqSectionModel> Sections);

public sealed record DetailFaqModel(string Id, string Eyebrow, string Heading, string CallLabel, IReadOnlyList<QuestionAnswer> Items);

/// <summary>The band at the bottom of a listing page that points to the other main category.</summary>
public sealed record CrossCategoryModel(string Id, string Ground, string Eyebrow, string Title, string Text, string LinkLabel, string Page);

/// <summary>A project card in the gallery and in the "recent work" blocks.</summary>
/// <param name="HeadingLevel">2 on the listing page, 3 inside a section that has its own h2.</param>
public sealed record WorkCardModel(WorkProject Project, int HeadingLevel, string Sizes, bool Large = false);

/// <summary>
/// The "recent work" block on product pages and the home page. With matching projects it shows up to
/// three cards; with none it shows a link to the gallery; with no projects at all it renders nothing.
/// </summary>
/// <param name="Filter">Catalog anchor the "see all" link filters by, or null for the whole gallery.</param>
/// <param name="TopSpace">False when the section before already ends with section spacing (the Care block on detail pages).</param>
public sealed record RecentWorkModel(string Heading, IReadOnlyList<WorkProject> Projects, string? Filter = null, bool TopSpace = true);
