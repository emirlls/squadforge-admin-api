namespace SquadForge.LinkPreviews;

/// <summary>What a link preview shows: the Open Graph tags messaging apps read from a shared link.</summary>
/// <param name="Url">The link itself, which people open in the web client.</param>
/// <param name="Image">Absolute URL; a team logo (square) or the site image (1200x630).</param>
/// <param name="IsWideImage">The site image suits a large preview card; a square logo a small thumbnail.</param>
/// <param name="Language">Language tag of the texts, e.g. "tr".</param>
public record OpenGraphPage(
    string Title,
    string Description,
    string Url,
    string Image,
    bool IsWideImage,
    string Language
);
