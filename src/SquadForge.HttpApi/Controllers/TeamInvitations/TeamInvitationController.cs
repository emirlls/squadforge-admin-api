using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Dtos.TeamInvitations;
using SquadForge.Dtos.Teams;
using SquadForge.Permissions.TeamInvitations;
using SquadForge.Services.TeamInvitations;
using Volo.Abp;

namespace SquadForge.Controllers.TeamInvitations;

[Authorize]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix)]
public class TeamInvitationController : SquadForgeController, ITeamInvitationAppService
{
    private readonly ITeamInvitationAppService _invitationAppService;

    public TeamInvitationController(ITeamInvitationAppService invitationAppService)
    {
        _invitationAppService = invitationAppService;
    }

    /// <summary>Creates a shareable join link for friends. Head coach only.</summary>
    [HttpPost("teams/{teamId:guid}/invitations")]
    [Authorize(TeamInvitationPermissions.Create)]
    public Task<TeamInvitationDto> CreateAsync(
        Guid teamId,
        TeamInvitationCreateDto input,
        CancellationToken cancellationToken = default)
        => _invitationAppService.CreateAsync(teamId, input, cancellationToken);

    /// <summary>Join links that can still be used. Head coach only.</summary>
    [HttpGet("teams/{teamId:guid}/invitations")]
    [Authorize(TeamInvitationPermissions.Default)]
    public Task<List<TeamInvitationDto>> GetListAsync(Guid teamId, CancellationToken cancellationToken = default)
        => _invitationAppService.GetListAsync(teamId, cancellationToken);

    /// <summary>Disables a join link. Head coach only.</summary>
    [HttpDelete("teams/{teamId:guid}/invitations/{invitationId:guid}")]
    [Authorize(TeamInvitationPermissions.Delete)]
    public Task RevokeAsync(Guid teamId, Guid invitationId, CancellationToken cancellationToken = default)
        => _invitationAppService.RevokeAsync(teamId, invitationId, cancellationToken);

    /// <summary>What the link shows before joining: team name, logo, squad size. Anonymous.</summary>
    [AllowAnonymous]
    [HttpGet("team-invitations/{token}")]
    public Task<TeamInvitationPreviewDto> GetPreviewAsync(string token, CancellationToken cancellationToken = default)
        => _invitationAppService.GetPreviewAsync(token, cancellationToken);

    /// <summary>Joins the team through the link.</summary>
    [HttpPost("team-invitations/{token}/accept")]
    [Authorize(TeamInvitationPermissions.Accept)]
    public Task<TeamDto> AcceptAsync(
        string token,
        TeamInvitationAcceptDto input,
        CancellationToken cancellationToken = default)
        => _invitationAppService.AcceptAsync(token, input, cancellationToken);
}
