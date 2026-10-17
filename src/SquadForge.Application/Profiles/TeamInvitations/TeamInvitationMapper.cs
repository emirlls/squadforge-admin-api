using SquadForge.Dtos.TeamInvitations;
using SquadForge.Entities.TeamInvitations;
using SquadForge.Links;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Timing;

namespace SquadForge.Profiles.TeamInvitations;

public class TeamInvitationMapper : ITransientDependency
{
    private readonly ISquadForgeLinkGenerator _linkGenerator;
    private readonly IClock _clock;

    public TeamInvitationMapper(ISquadForgeLinkGenerator linkGenerator, IClock clock)
    {
        _linkGenerator = linkGenerator;
        _clock = clock;
    }

    public TeamInvitationDto ToDto(TeamInvitation invitation)
    {
        return new TeamInvitationDto(
            invitation.Id,
            invitation.TeamId,
            invitation.Token,
            _linkGenerator.GetTeamInvitationLink(invitation.Token),
            invitation.ExpiresAt,
            invitation.MaxUses,
            invitation.UseCount,
            invitation.IsRevoked,
            invitation.IsUsableAt(_clock.Now),
            invitation.CreationTime
        );
    }
}
