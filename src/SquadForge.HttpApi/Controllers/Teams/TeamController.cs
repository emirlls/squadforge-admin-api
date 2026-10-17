using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Constants;
using SquadForge.Dtos.Teams;
using SquadForge.Permissions.Teams;
using SquadForge.Services.Teams;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Content;

namespace SquadForge.Controllers.Teams;

[Authorize]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix + "/teams")]
public class TeamController : SquadForgeController, ITeamAppService
{
    private const int LogoCacheSeconds = 7 * 24 * 60 * 60;
    private const long LogoRequestSizeLimit = TeamLogoConstants.MaxSizeInBytes + 64 * 1024;

    private readonly ITeamAppService _teamAppService;

    public TeamController(ITeamAppService teamAppService)
    {
        _teamAppService = teamAppService;
    }

    /// <summary>Creates a team; the caller becomes its head coach (teknik direktör).</summary>
    [HttpPost]
    [Authorize(TeamPermissions.Create)]
    public Task<TeamDto> CreateAsync(TeamCreateDto input, CancellationToken cancellationToken = default)
        => _teamAppService.CreateAsync(input, cancellationToken);

    /// <summary>Team profile with the full squad, roles and voted skill ratings.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(TeamPermissions.Default)]
    public Task<TeamDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => _teamAppService.GetAsync(id, cancellationToken);

    /// <summary>Teams the current user plays in or coaches.</summary>
    [HttpGet("mine")]
    [Authorize(TeamPermissions.Default)]
    public Task<List<TeamSummaryDto>> GetMyTeamsAsync(CancellationToken cancellationToken = default)
        => _teamAppService.GetMyTeamsAsync(cancellationToken);

    /// <summary>Admin: every team on the platform. Requires <c>SquadForge.Teams.ViewAll</c>.</summary>
    [HttpGet("/" + SquadForgeRemoteServiceConsts.RoutePrefix + "/admin/teams")]
    [Authorize(TeamPermissions.ViewAll)]
    public Task<PagedResultDto<TeamSummaryDto>> GetAllAsync(
        [FromQuery] TeamAdminListInput input,
        CancellationToken cancellationToken = default)
        => _teamAppService.GetAllAsync(input, cancellationToken);

    /// <summary>Renames the team and updates its colors, short name and home ground. Head coach only.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(TeamPermissions.Update)]
    public Task<TeamDto> UpdateAsync(Guid id, TeamUpdateDto input, CancellationToken cancellationToken = default)
        => _teamAppService.UpdateAsync(id, input, cancellationToken);

    /// <summary>Disbands the team. Head coach only; pending matches must be settled or cancelled first.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(TeamPermissions.Delete)]
    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => _teamAppService.DeleteAsync(id, cancellationToken);

    /// <summary>Uploads the team logo (PNG, JPEG or WEBP, max 2 MB) to object storage. Head coach only.</summary>
    [HttpPost("{id:guid}/logo")]
    [RequestSizeLimit(LogoRequestSizeLimit)]
    [Authorize(TeamPermissions.Update)]
    public Task<TeamDto> UploadLogoAsync(
        Guid id,
        [FromForm] IRemoteStreamContent file,
        CancellationToken cancellationToken = default)
        => _teamAppService.UploadLogoAsync(id, file, cancellationToken);

    /// <summary>Removes the team logo. Head coach only.</summary>
    [HttpDelete("{id:guid}/logo")]
    [Authorize(TeamPermissions.Update)]
    public Task DeleteLogoAsync(Guid id, CancellationToken cancellationToken = default)
        => _teamAppService.DeleteLogoAsync(id, cancellationToken);

    /// <summary>Streams the team logo. Public and cacheable: logo URLs change whenever the image changes.</summary>
    [AllowAnonymous]
    [HttpGet("{id:guid}/logo")]
    public async Task<IRemoteStreamContent> GetLogoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var logo = await _teamAppService.GetLogoAsync(id, cancellationToken);
        Response.Headers.CacheControl = $"public, max-age={LogoCacheSeconds}";
        return logo;
    }

    /// <summary>Updates a player card (name, shirt number, positions, foot). Players edit their own; the coach edits anyone's.</summary>
    [HttpPut("{id:guid}/members/{memberId:guid}")]
    [Authorize(TeamPermissions.Update)]
    public Task<TeamMemberDto> UpdateMemberAsync(
        Guid id,
        Guid memberId,
        TeamMemberUpdateDto input,
        CancellationToken cancellationToken = default)
        => _teamAppService.UpdateMemberAsync(id, memberId, input, cancellationToken);

    /// <summary>Releases a player from the squad. Head coach only.</summary>
    [HttpDelete("{id:guid}/members/{memberId:guid}")]
    [Authorize(TeamPermissions.ManageMembers)]
    public Task RemoveMemberAsync(Guid id, Guid memberId, CancellationToken cancellationToken = default)
        => _teamAppService.RemoveMemberAsync(id, memberId, cancellationToken);

    /// <summary>Leaves the team. The head coach has to hand over the role first.</summary>
    [HttpPost("{id:guid}/leave")]
    [Authorize(TeamPermissions.Default)]
    public Task LeaveAsync(Guid id, CancellationToken cancellationToken = default)
        => _teamAppService.LeaveAsync(id, cancellationToken);

    /// <summary>Hands the head coach role to another member. Head coach only.</summary>
    [HttpPost("{id:guid}/members/{memberId:guid}/make-head-coach")]
    [Authorize(TeamPermissions.ManageMembers)]
    public Task<TeamDto> TransferHeadCoachAsync(Guid id, Guid memberId, CancellationToken cancellationToken = default)
        => _teamAppService.TransferHeadCoachAsync(id, memberId, cancellationToken);
}
