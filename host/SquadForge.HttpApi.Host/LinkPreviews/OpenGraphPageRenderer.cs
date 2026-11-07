using System.Text;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace SquadForge.LinkPreviews;

/// <summary>
/// The HTML a link-preview crawler gets: Open Graph and Twitter tags, plus the same text and a link in the body.
/// Every value is HTML-encoded, as team and coach names are chosen by users. Nothing runs on the page.
/// </summary>
public static class OpenGraphPageRenderer
{
    public const string SiteName = "SquadForge";

    /// <summary>Size of the site image (the web client's og-image.jpg).</summary>
    private const int WideImageWidth = 1200;
    private const int WideImageHeight = 630;

    public static string Render(OpenGraphPage page)
    {
        var title = Encode(page.Title);
        var description = Encode(page.Description);
        var url = Encode(page.Url);
        var image = Encode(page.Image);

        var html = new StringBuilder()
            .Append("<!doctype html>")
            .Append($"<html lang=\"{Encode(page.Language)}\"><head>")
            .Append("<meta charset=\"utf-8\">")
            .Append($"<title>{title}</title>")
            .Append($"<meta name=\"description\" content=\"{description}\">")
            // Invitation links are private; previews are for the people they are sent to, not search engines.
            .Append("<meta name=\"robots\" content=\"noindex, nofollow\">")
            .Append("<meta property=\"og:type\" content=\"website\">")
            .Append($"<meta property=\"og:site_name\" content=\"{SiteName}\">")
            .Append($"<meta property=\"og:title\" content=\"{title}\">")
            .Append($"<meta property=\"og:description\" content=\"{description}\">")
            .Append($"<meta property=\"og:url\" content=\"{url}\">")
            .Append($"<meta property=\"og:image\" content=\"{image}\">");

        if (page.IsWideImage)
        {
            html.Append($"<meta property=\"og:image:width\" content=\"{WideImageWidth}\">")
                .Append($"<meta property=\"og:image:height\" content=\"{WideImageHeight}\">");
        }

        return html
            .Append($"<meta name=\"twitter:card\" content=\"{(page.IsWideImage ? "summary_large_image" : "summary")}\">")
            .Append("</head><body>")
            .Append($"<h1>{title}</h1><p>{description}</p><p><a href=\"{url}\">{url}</a></p>")
            .Append("</body></html>")
            .ToString();
    }

    /// <summary>Escapes markup characters only; Turkish letters stay readable in the source crawlers parse.</summary>
    private static readonly HtmlEncoder Encoder = HtmlEncoder.Create(UnicodeRanges.All);

    private static string Encode(string value) => Encoder.Encode(value);
}
