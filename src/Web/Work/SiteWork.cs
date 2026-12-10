namespace BowRiver.Web.Work;

/// <summary>
/// The projects in "Our work". To add one: put its photos in <c>wwwroot/img/photos/work/</c> (EXIF and GPS
/// removed, WebP at 480, 960 and 1440 px) and add a record here (spec 010).
/// </summary>
/// <remarks>
/// Every project below is a SAMPLE for the owner's review, built from Unsplash photos (sources in
/// spec 010). They carry <c>IsSample</c>, show a "Sample project" label, and must be deleted before launch.
/// </remarks>
public static class SiteWork
{
    private static readonly DateTimeOffset SampleRelease = new(2026, 12, 10, 0, 0, 0, TimeSpan.Zero);

    public static IReadOnlyList<WorkProject> Projects { get; } =
    [
        new(
            Slug: "silver-springs-bungalow-lvp",
            Title: "Wood-look vinyl through a whole bungalow",
            Description: "A Silver Springs bungalow with one wood-look vinyl plank floor from the front door to the attic bedroom: 1,150 sq ft fitted in three days, with new trim.",
            Neighbourhood: "Silver Springs",
            Rooms: "Living room, dining room, kitchen and attic bedroom",
            Materials: ["lvp-lvt", "baseboards"],
            AreaSqFt: 1150,
            Steps: null,
            Duration: "3 days",
            CompletedOn: new(2026, 11, 1),
            PublishedAtUtc: SampleRelease,
            Story:
            [
                "The owners wanted one floor from the front door to the back of the kitchen, with no thresholds between rooms, and something that would stand up to two dogs.",
                "We took up worn carpet and old sheet vinyl, levelled two low spots by the kitchen and ran a light grey oak-look rigid-core plank through every room, including the attic bedroom.",
                "New white baseboards and matching stair nosing finished the edges.",
            ],
            Hero: new("silver-springs-lvp-1", 960, 640, "Sample photo: an empty living room with grey walls and light grey wood-look plank flooring running into a bright sunroom."),
            More:
            [
                new("silver-springs-lvp-2", 960, 642, "Sample photo: a kitchen with grey cabinets and stainless steel appliances on the same light wood-look plank floor."),
                new("silver-springs-lvp-3", 960, 638, "Sample photo: a front room with a white door, a floor vent and grey wood-look planks laid lengthwise."),
                new("silver-springs-lvp-4", 960, 640, "Sample photo: an attic bedroom under a sloped ceiling with a modern chandelier and pale wood-look flooring."),
            ],
            IsSample: true),
        new(
            Slug: "montgomery-oak-main-floor",
            Title: "Oak strip hardwood for a 1950s main floor",
            Description: "Red oak strip hardwood laid over the original subfloor of a 1950s Montgomery main floor: 820 sq ft in three days, with taller baseboards to suit the house.",
            Neighbourhood: "Montgomery",
            Rooms: "Living room, hallway and two bedrooms",
            Materials: ["hardwood", "baseboards"],
            AreaSqFt: 820,
            Steps: null,
            Duration: "3 days",
            CompletedOn: new(2026, 10, 1),
            PublishedAtUtc: SampleRelease,
            Story:
            [
                "Under the old carpet was a plank subfloor in good shape, so the house could have solid wood again.",
                "We laid 2¼-inch red oak strip, finished in a warm satin tone that suits the original doors and trim, and replaced the baseboards to match the taller profile of the era.",
            ],
            Hero: new("montgomery-hardwood-1", 960, 640, "Sample photo: a long empty living room with blue-grey walls, a picture window and warm oak strip hardwood."),
            More:
            [
                new("montgomery-hardwood-2", 960, 640, "Sample photo: a living room with a large window, a white door and polished oak strip flooring."),
                new("montgomery-hardwood-3", 960, 640, "Sample photo: an arched opening between two rooms, both floored in the same warm oak strip."),
                new("montgomery-hardwood-4", 960, 642, "Sample photo: a bedroom corner with blue-grey walls, a white door and deep brown oak strip flooring."),
            ],
            IsSample: true),
        new(
            Slug: "tuscany-basement-vinyl",
            Title: "A finished basement in grey wood-look vinyl",
            Description: "A new Tuscany basement floored in grey wood-look rigid-core vinyl over a ground-flat slab: 900 sq ft in two days, with clean edges at the stairs and drain.",
            Neighbourhood: "Tuscany",
            Rooms: "Rec room, home office and the landing at the stairs",
            Materials: ["vinyl", "baseboards"],
            AreaSqFt: 900,
            Steps: null,
            Duration: "2 days",
            CompletedOn: new(2026, 9, 1),
            PublishedAtUtc: SampleRelease,
            Story:
            [
                "A newly framed basement on a concrete slab. The moisture reading was fine, but the slab had a ridge along an old crack that we ground flat first.",
                "Rigid-core vinyl plank with an attached pad went down over the whole level, with trim around the floor drain and a clean edge at the bottom stair.",
            ],
            Hero: new("tuscany-basement-1", 960, 640, "Sample photo: a long finished basement with white walls, a support post and grey-brown wood-look vinyl plank."),
            More:
            [
                new("tuscany-basement-2", 960, 640, "Sample photo: the bottom of a white basement staircase opening onto the same wood-look vinyl floor."),
                new("tuscany-basement-3", 960, 640, "Sample photo: a basement room with a small high window and wood-look vinyl plank running to the walls."),
            ],
            IsSample: true),
        new(
            Slug: "varsity-stair-carpet",
            Title: "New carpet on a straight staircase",
            Description: "Fourteen steps in a Varsity home recarpeted in a dense, light oatmeal cut pile over a firm stair pad, wrapped tight over each nose and finished in one day.",
            Neighbourhood: "Varsity",
            Rooms: "Staircase and the upper landing",
            Materials: ["carpet"],
            AreaSqFt: null,
            Steps: 14,
            Duration: "One day",
            CompletedOn: new(2026, 8, 1),
            PublishedAtUtc: SampleRelease,
            Story:
            [
                "The old carpet had worn through at the nose of every step. We fitted a dense, low cut pile in a light oatmeal colour over a firm stair pad, wrapped tightly over each nose.",
                "The wooden handrail and the stringer stay visible, so the stairs read as part of the hall.",
            ],
            Hero: new("varsity-stairs-1", 960, 1120, "Sample photo: a straight staircase with light beige carpet, a wooden handrail and a window at the top."),
            More:
            [
                new("varsity-stairs-2", 960, 1120, "Sample photo: a close view of carpeted steps beside a polished wooden handrail."),
            ],
            IsSample: true),
        new(
            Slug: "valley-ridge-wide-oak",
            Title: "Wide engineered oak for an open kitchen and dining room",
            Description: "Wide pale engineered oak glued down over in-floor heat in a Valley Ridge kitchen and dining room: 640 sq ft in two days, run under the island toe-kick.",
            Neighbourhood: "Valley Ridge",
            Rooms: "Kitchen and dining room",
            Materials: ["hardwood"],
            AreaSqFt: 640,
            Steps: null,
            Duration: "2 days",
            CompletedOn: new(2026, 7, 1),
            PublishedAtUtc: SampleRelease,
            Story:
            [
                "Wide, pale engineered oak was the owners' choice for an open kitchen over in-floor heat.",
                "We glued it down so it stays flat as the heating cycles, and ran it under the island toe-kick so the floor looks continuous.",
            ],
            Hero: new("valley-ridge-oak-1", 960, 641, "Sample photo: a bright dining room with a long table, black-framed windows and pale wide-plank oak flooring."),
            More:
            [
                new("valley-ridge-oak-2", 960, 768, "Sample photo: a modern kitchen with light wood cabinets and an island on pale oak flooring."),
            ],
            IsSample: true),
    ];
}
