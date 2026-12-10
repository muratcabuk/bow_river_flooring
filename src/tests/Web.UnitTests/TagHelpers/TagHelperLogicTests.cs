using BowRiver.Web.TagHelpers;

namespace BowRiver.Web.UnitTests.TagHelpers;

public sealed class TagHelperLogicTests
{
    [Fact]
    public void SrcSet_lists_each_width_through_the_version_provider()
    {
        var srcset = SrcSet.Build("plank", SrcSet.ParseWidths("960 480"), path => path + "?v=1");

        srcset.ShouldBe("/img/photos/plank-480.webp?v=1 480w, /img/photos/plank-960.webp?v=1 960w");
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("-480")]
    public void ParseWidths_rejects_bad_input(string widths) =>
        Should.Throw<Exception>(() => SrcSet.ParseWidths(widths));

    [Fact]
    public void Lucide_icons_are_marked_decorative_and_lose_their_size_and_class()
    {
        const string raw = """
            <!-- @license lucide-static v1 -->
            <svg
              class="lucide lucide-phone"
              xmlns="http://www.w3.org/2000/svg"
              width="24"
              height="24"
              viewBox="0 0 24 24"
            >
              <path d="M1 1" />
            </svg>
            """;

        var svg = SvgIcons.NormaliseLucide(raw);

        svg.ShouldStartWith("<svg aria-hidden=\"true\" focusable=\"false\" class=\"icon\" ");
        svg.ShouldNotContain("lucide-phone");
        svg.ShouldNotContain("width=\"24\"");
        svg.ShouldNotContain("<!--");
        svg.ShouldContain("<path d=\"M1 1\" />");
    }

    [Fact]
    public void Brand_icons_drop_their_title_and_fill_with_current_colour()
    {
        const string raw = """<svg role="img" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg"><title>Facebook</title><path d="M9"/></svg>""";

        SvgIcons.NormaliseBrand(raw).ShouldBe(
            """<svg aria-hidden="true" focusable="false" class="icon icon-brand" fill="currentColor" viewBox="0 0 24 24"><path d="M9"/></svg>""");
    }
}
