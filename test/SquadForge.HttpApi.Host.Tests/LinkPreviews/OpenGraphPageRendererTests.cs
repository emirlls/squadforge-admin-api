using Shouldly;
using Xunit;

namespace SquadForge.LinkPreviews;

public class OpenGraphPageRendererTests
{
    private static OpenGraphPage Page(string title = "Mavi Şimşekler seni takıma çağırıyor", bool wide = false) => new(
        title,
        "Emre Aydın, seni SquadForge’da Mavi Şimşekler kadrosuna davet ediyor.",
        "https://squadforge.com.tr/join/team/abc",
        "https://api.squadforge.com.tr/api/squad-forge/teams/1/logo?v=2",
        wide,
        "tr");

    [Fact]
    public void The_page_carries_the_open_graph_tags_messaging_apps_read()
    {
        var html = OpenGraphPageRenderer.Render(Page());

        html.ShouldContain("<html lang=\"tr\">");
        html.ShouldContain("<meta property=\"og:title\" content=\"Mavi Şimşekler seni takıma çağırıyor\">");
        html.ShouldContain("<meta property=\"og:url\" content=\"https://squadforge.com.tr/join/team/abc\">");
        html.ShouldContain("<meta property=\"og:image\" content=\"https://api.squadforge.com.tr/api/squad-forge/teams/1/logo?v=2\">");
        html.ShouldContain("<meta name=\"robots\" content=\"noindex, nofollow\">");
    }

    [Fact]
    public void A_square_logo_gets_a_small_card_and_the_site_image_a_large_one_with_its_size()
    {
        var logo = OpenGraphPageRenderer.Render(Page(wide: false));
        logo.ShouldContain("content=\"summary\"");
        logo.ShouldNotContain("og:image:width");

        var site = OpenGraphPageRenderer.Render(Page(wide: true));
        site.ShouldContain("content=\"summary_large_image\"");
        site.ShouldContain("<meta property=\"og:image:width\" content=\"1200\">");
    }

    [Fact]
    public void Names_chosen_by_users_cannot_break_out_of_the_markup()
    {
        var html = OpenGraphPageRenderer.Render(Page(title: "\"><script>alert(1)</script>"));

        html.ShouldNotContain("<script>");
        html.ShouldContain("&quot;&gt;&lt;script&gt;alert(1)&lt;/script&gt;");
    }

    [Fact]
    public void The_logo_url_keeps_its_query_string_escaped_for_html()
    {
        var html = OpenGraphPageRenderer.Render(Page() with { Image = "https://api.squadforge.com.tr/logo?v=2&s=1" });

        html.ShouldContain("content=\"https://api.squadforge.com.tr/logo?v=2&amp;s=1\"");
    }
}
