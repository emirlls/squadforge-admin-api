namespace SquadForge.Links;

/// <summary>Configured from the <c>SquadForge:Links</c> section.</summary>
public class SquadForgeLinkOptions
{
    public const string SectionName = "SquadForge:Links";
    public const string TokenPlaceholder = "{token}";

    /// <summary>The client app that opens invitation links, e.g. https://app.squadforge.io.</summary>
    public string ClientAppUrl { get; set; } = "http://localhost:4200";

    /// <summary>Public base address of this API; empty produces relative URLs.</summary>
    public string ApiBaseUrl { get; set; } = string.Empty;

    public string TeamInvitationPath { get; set; } = "/join/team/" + TokenPlaceholder;

    public string MatchInvitationPath { get; set; } = "/join/match/" + TokenPlaceholder;
}
