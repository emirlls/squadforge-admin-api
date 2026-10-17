using SquadForge.Entities.Teams;

namespace SquadForge.Links;

public interface ISquadForgeLinkGenerator
{
    string GetTeamInvitationLink(string token);

    string GetMatchInvitationLink(string token);

    /// <summary>Versioned logo URL so clients refetch the image only when it changes.</summary>
    string? GetTeamLogoUrl(Team team);
}
