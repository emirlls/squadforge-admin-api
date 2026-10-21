using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Dtos.Matches;
using SquadForge.Permissions.Matches;
using SquadForge.Services.Matches;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace SquadForge.Controllers.Matches;

[Authorize]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix + "/matches")]
public class MatchController : SquadForgeController, IMatchAppService
{
    private readonly IMatchAppService _matchAppService;

    public MatchController(IMatchAppService matchAppService)
    {
        _matchAppService = matchAppService;
    }

    /// <summary>Creates a challenge; send the returned invitation link to the rival head coach.</summary>
    [HttpPost]
    [Authorize(MatchPermissions.Create)]
    public Task<MatchDto> CreateAsync(MatchCreateDto input, CancellationToken cancellationToken = default)
        => _matchAppService.CreateAsync(input, cancellationToken);

    /// <summary>What the rival coach sees after opening the challenge link, incl. the teams they can accept with.</summary>
    [HttpGet("invitations/{token}")]
    [Authorize(MatchPermissions.Default)]
    public Task<MatchInvitationPreviewDto> GetInvitationPreviewAsync(string token, CancellationToken cancellationToken = default)
        => _matchAppService.GetInvitationPreviewAsync(token, cancellationToken);

    /// <summary>Accepts the challenge on behalf of a team the caller coaches.</summary>
    [HttpPost("invitations/{token}/accept")]
    [Authorize(MatchPermissions.Accept)]
    public Task<MatchDto> AcceptInvitationAsync(
        string token,
        MatchInvitationAcceptDto input,
        CancellationToken cancellationToken = default)
        => _matchAppService.AcceptInvitationAsync(token, input, cancellationToken);

    /// <summary>Issues a fresh challenge link (the old one stops working). Home coach only.</summary>
    [HttpPost("{id:guid}/invitation/renew")]
    [Authorize(MatchPermissions.Create)]
    public Task<MatchDto> RenewInvitationAsync(
        Guid id,
        MatchInvitationRenewDto input,
        CancellationToken cancellationToken = default)
        => _matchAppService.RenewInvitationAsync(id, input, cancellationToken);

    /// <summary>Match details for members of either team.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(MatchPermissions.Default)]
    public Task<MatchDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => _matchAppService.GetAsync(id, cancellationToken);

    /// <summary>Fixtures and results of a team.</summary>
    [HttpGet]
    [Authorize(MatchPermissions.Default)]
    public Task<PagedResultDto<MatchSummaryDto>> GetListAsync(
        [FromQuery] MatchListInput input,
        CancellationToken cancellationToken = default)
        => _matchAppService.GetListAsync(input, cancellationToken);

    /// <summary>Sets kick-off time, duration, venue and notes. Either head coach.</summary>
    [HttpPut("{id:guid}/details")]
    [Authorize(MatchPermissions.Update)]
    public Task<MatchDto> UpdateDetailsAsync(
        Guid id,
        MatchDetailsUpdateDto input,
        CancellationToken cancellationToken = default)
        => _matchAppService.UpdateDetailsAsync(id, input, cancellationToken);

    /// <summary>Submits a complete lineup as the team sheet. Head coach of that side.</summary>
    [HttpPut("{id:guid}/team-sheet")]
    [Authorize(MatchPermissions.Update)]
    public Task<MatchDto> SubmitTeamSheetAsync(
        Guid id,
        MatchTeamSheetSubmitDto input,
        CancellationToken cancellationToken = default)
        => _matchAppService.SubmitTeamSheetAsync(id, input, cancellationToken);

    /// <summary>Reports the final score; it becomes official once the other head coach agrees.</summary>
    [HttpPost("{id:guid}/result")]
    [Authorize(MatchPermissions.Result)]
    public Task<MatchDto> SubmitResultAsync(
        Guid id,
        MatchResultSubmitDto input,
        CancellationToken cancellationToken = default)
        => _matchAppService.SubmitResultAsync(id, input, cancellationToken);

    /// <summary>Confirms the score reported by the other head coach.</summary>
    [HttpPost("{id:guid}/result/confirm")]
    [Authorize(MatchPermissions.Result)]
    public Task<MatchDto> ConfirmResultAsync(Guid id, CancellationToken cancellationToken = default)
        => _matchAppService.ConfirmResultAsync(id, cancellationToken);

    /// <summary>Calls the match off. Either head coach, until the result is confirmed.</summary>
    [HttpPost("{id:guid}/cancel")]
    [Authorize(MatchPermissions.Cancel)]
    public Task<MatchDto> CancelAsync(Guid id, MatchCancelDto input, CancellationToken cancellationToken = default)
        => _matchAppService.CancelAsync(id, input, cancellationToken);
}
