using System;
using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Entities.TeamInvitations;
using SquadForge.Entities.Teams;
using SquadForge.Managers.Teams;
using SquadForge.Security;
using SquadForge.Settings;
using Volo.Abp;
using Volo.Abp.Domain.Services;
using Volo.Abp.Settings;

namespace SquadForge.Managers.TeamInvitations;

public class TeamInvitationManager : DomainService
{
    private readonly IInvitationTokenGenerator _tokenGenerator;
    private readonly ISettingProvider _settingProvider;
    private readonly TeamManager _teamManager;

    public TeamInvitationManager(
        IInvitationTokenGenerator tokenGenerator,
        ISettingProvider settingProvider,
        TeamManager teamManager
    )
    {
        _tokenGenerator = tokenGenerator;
        _settingProvider = settingProvider;
        _teamManager = teamManager;
    }

    public async Task<TeamInvitation> CreateAsync(Team team, Guid requestedByUserId, int? validityHours, int? maxUses)
    {
        team.EnsureIsHeadCoach(requestedByUserId);

        var hours = validityHours
                    ?? await _settingProvider.GetAsync<int>(SquadForgeSettings.TeamInvitationDefaultValidityHours);
        if (hours is < TeamInvitationConstants.MinValidityHours or > TeamInvitationConstants.MaxValidityHours)
        {
            throw new BusinessException(ExceptionCodes.TeamInvitation.InvalidValidity)
                .WithData("Min", TeamInvitationConstants.MinValidityHours)
                .WithData("Max", TeamInvitationConstants.MaxValidityHours);
        }

        if (maxUses is < 1 or > TeamInvitationConstants.MaxUsesLimit)
        {
            throw new BusinessException(ExceptionCodes.TeamInvitation.InvalidMaxUses)
                .WithData("Max", TeamInvitationConstants.MaxUsesLimit);
        }

        return new TeamInvitation(
            GuidGenerator.Create(),
            team.Id,
            _tokenGenerator.Generate(),
            Clock.Now.AddHours(hours),
            maxUses,
            team.TenantId
        );
    }

    /// <summary>
    /// Joins the user to the team. Membership is checked before the link is consumed, so an existing member
    /// re-opening the link does not burn one of its uses.
    /// </summary>
    public async Task<TeamMember> AcceptAsync(TeamInvitation invitation, Team team, Guid userId, string displayName)
    {
        if (invitation.TeamId != team.Id)
        {
            throw new ArgumentException("The invitation does not belong to the given team.", nameof(team));
        }

        if (team.IsMember(userId))
        {
            throw new BusinessException(ExceptionCodes.Team.AlreadyMember);
        }

        invitation.RegisterUse(Clock.Now);
        return await _teamManager.AddMemberAsync(team, userId, displayName);
    }
}
