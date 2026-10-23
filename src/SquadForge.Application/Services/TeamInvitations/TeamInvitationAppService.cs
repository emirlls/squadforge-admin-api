using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Constants;
using SquadForge.Dtos.TeamInvitations;
using SquadForge.Dtos.Teams;
using SquadForge.Entities.TeamInvitations;
using SquadForge.Entities.Teams;
using SquadForge.Extensions;
using SquadForge.Links;
using SquadForge.Managers.TeamInvitations;
using SquadForge.Permissions.TeamInvitations;
using SquadForge.Profiles.TeamInvitations;
using SquadForge.Profiles.Teams;
using SquadForge.Repositories.TeamInvitations;
using SquadForge.Repositories.Teams;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Users;

namespace SquadForge.Services.TeamInvitations;

[Authorize]
public class TeamInvitationAppService : SquadForgeAppService, ITeamInvitationAppService
{
    private readonly ITeamRepository _teamRepository;
    private readonly ITeamInvitationRepository _invitationRepository;
    private readonly TeamInvitationManager _invitationManager;
    private readonly TeamInvitationMapper _invitationMapper;
    private readonly TeamMapper _teamMapper;
    private readonly ISquadForgeLinkGenerator _linkGenerator;
    private readonly IProfilePhotoUrlProvider _photoUrlProvider;

    public TeamInvitationAppService(
        ITeamRepository teamRepository,
        ITeamInvitationRepository invitationRepository,
        TeamInvitationManager invitationManager,
        TeamInvitationMapper invitationMapper,
        TeamMapper teamMapper,
        ISquadForgeLinkGenerator linkGenerator,
        IProfilePhotoUrlProvider photoUrlProvider
    )
    {
        _teamRepository = teamRepository;
        _invitationRepository = invitationRepository;
        _invitationManager = invitationManager;
        _invitationMapper = invitationMapper;
        _teamMapper = teamMapper;
        _linkGenerator = linkGenerator;
        _photoUrlProvider = photoUrlProvider;
    }

    [Authorize(TeamInvitationPermissions.Create)]
    public async Task<TeamInvitationDto> CreateAsync(
        Guid teamId,
        TeamInvitationCreateDto input,
        CancellationToken cancellationToken = default
    )
    {
        var team = await _teamRepository.GetAsync(teamId, includeDetails: false, cancellationToken);
        var usable = await _invitationRepository.GetUsableListAsync(teamId, Clock.Now, cancellationToken);
        if (usable.Count >= TeamInvitationConstants.MaxUsablePerTeam)
        {
            throw new BusinessException(ExceptionCodes.TeamInvitation.TooManyUsable)
                .WithData("Max", TeamInvitationConstants.MaxUsablePerTeam);
        }

        var invitation = await _invitationManager.CreateAsync(team, CurrentUser.GetId(), input.ValidityHours, input.MaxUses);

        await _invitationRepository.InsertAsync(invitation, autoSave: true, cancellationToken);
        return _invitationMapper.ToDto(invitation);
    }

    [Authorize(TeamInvitationPermissions.Default)]
    public async Task<List<TeamInvitationDto>> GetListAsync(Guid teamId, CancellationToken cancellationToken = default)
    {
        var team = await _teamRepository.GetAsync(teamId, includeDetails: false, cancellationToken);
        team.EnsureIsHeadCoach(CurrentUser.GetId());

        var invitations = await _invitationRepository.GetUsableListAsync(teamId, Clock.Now, cancellationToken);
        return invitations.Select(_invitationMapper.ToDto).ToList();
    }

    [Authorize(TeamInvitationPermissions.Delete)]
    public async Task RevokeAsync(Guid teamId, Guid invitationId, CancellationToken cancellationToken = default)
    {
        var team = await _teamRepository.GetAsync(teamId, includeDetails: false, cancellationToken);
        team.EnsureIsHeadCoach(CurrentUser.GetId());

        var invitation = await _invitationRepository.GetAsync(invitationId, cancellationToken: cancellationToken);
        if (invitation.TeamId != teamId)
        {
            throw new EntityNotFoundException(typeof(TeamInvitation), invitationId);
        }

        invitation.Revoke();
        await _invitationRepository.UpdateAsync(invitation, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// Anonymous on purpose: a friend can see which team invited them before signing up. A link that can no
    /// longer be used reveals nothing (not found), except to members, who are sent on to their team.
    /// </summary>
    [AllowAnonymous]
    public async Task<TeamInvitationPreviewDto> GetPreviewAsync(string token, CancellationToken cancellationToken = default)
    {
        var invitation = await FindInvitationAsync(token, cancellationToken);
        var team = await _teamRepository.GetAsync(invitation.TeamId, includeDetails: true, cancellationToken);
        var isMember = CurrentUser.IsAuthenticated && team.IsMember(CurrentUser.GetId());
        if (!isMember && !invitation.IsUsableAt(Clock.Now))
        {
            throw new BusinessException(ExceptionCodes.TeamInvitation.NotFound);
        }

        var headCoach = team.GetMemberByUserId(team.HeadCoachUserId);

        return new TeamInvitationPreviewDto(
            team.Id,
            team.Name,
            team.ShortName,
            _linkGenerator.GetTeamLogoUrl(team),
            team.PrimaryColor,
            team.Members.Count,
            headCoach.DisplayName,
            invitation.ExpiresAt,
            invitation.IsUsableAt(Clock.Now),
            isMember
        );
    }

    [Authorize(TeamInvitationPermissions.Accept)]
    public async Task<TeamDto> AcceptAsync(
        string token,
        TeamInvitationAcceptDto input,
        CancellationToken cancellationToken = default
    )
    {
        var invitation = await FindInvitationAsync(token, cancellationToken);
        var team = await _teamRepository.GetAsync(invitation.TeamId, includeDetails: true, cancellationToken);

        var member = await _invitationManager.AcceptAsync(
            invitation,
            team,
            CurrentUser.GetId(),
            input.DisplayName.TrimToNull() ?? CurrentUser.GetDisplayName()
        );

        if (input.PrimaryPosition.HasValue)
        {
            team.UpdateMemberProfile(member.Id, member.DisplayName, null, input.PrimaryPosition, null, null);
        }

        await _invitationRepository.UpdateAsync(invitation, cancellationToken: cancellationToken);
        await _teamRepository.UpdateAsync(team, autoSave: true, cancellationToken);
        return await ToDtoAsync(team, cancellationToken);
    }

    private async Task<TeamDto> ToDtoAsync(Team team, CancellationToken cancellationToken)
    {
        var photoUrls = await _photoUrlProvider.GetUrlsAsync(team.Members.Select(m => m.UserId), cancellationToken);
        return _teamMapper.ToDto(team, photoUrls);
    }

    private async Task<TeamInvitation> FindInvitationAsync(string token, CancellationToken cancellationToken)
    {
        return await _invitationRepository.FindByTokenAsync(token, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.TeamInvitation.NotFound);
    }
}
