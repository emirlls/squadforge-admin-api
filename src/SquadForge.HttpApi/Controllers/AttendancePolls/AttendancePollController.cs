using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Dtos.AttendancePolls;
using SquadForge.Permissions.AttendancePolls;
using SquadForge.Services.AttendancePolls;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace SquadForge.Controllers.AttendancePolls;

[Authorize]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix)]
public class AttendancePollController : SquadForgeController, IAttendancePollAppService
{
    private readonly IAttendancePollAppService _attendancePollAppService;

    public AttendancePollController(IAttendancePollAppService attendancePollAppService)
    {
        _attendancePollAppService = attendancePollAppService;
    }

    /// <summary>Asks the whole team or selected members who is coming, for a match or a game of the team's own. Head coach only.</summary>
    [HttpPost("teams/{teamId:guid}/attendance-polls")]
    [Authorize(AttendancePollPermissions.Create)]
    public Task<AttendancePollDto> CreateAsync(
        Guid teamId,
        AttendancePollCreateDto input,
        CancellationToken cancellationToken = default)
        => _attendancePollAppService.CreateAsync(teamId, input, cancellationToken);

    /// <summary>The team's attendance polls with their counts and the current user's answer.</summary>
    [HttpGet("teams/{teamId:guid}/attendance-polls")]
    [Authorize(AttendancePollPermissions.Default)]
    public Task<PagedResultDto<AttendancePollSummaryDto>> GetListAsync(
        Guid teamId,
        [FromQuery] AttendancePollListInput input,
        CancellationToken cancellationToken = default)
        => _attendancePollAppService.GetListAsync(teamId, input, cancellationToken);

    /// <summary>Who is asked and what everyone answered.</summary>
    [HttpGet("attendance-polls/{pollId:guid}")]
    [Authorize(AttendancePollPermissions.Default)]
    public Task<AttendancePollDto> GetAsync(Guid pollId, CancellationToken cancellationToken = default)
        => _attendancePollAppService.GetAsync(pollId, cancellationToken);

    /// <summary>Answers yes, no or maybe, or changes the answer, until the game starts.</summary>
    [HttpPut("attendance-polls/{pollId:guid}/response")]
    [Authorize(AttendancePollPermissions.Respond)]
    public Task<AttendancePollDto> RespondAsync(
        Guid pollId,
        AttendanceRespondDto input,
        CancellationToken cancellationToken = default)
        => _attendancePollAppService.RespondAsync(pollId, input, cancellationToken);

    /// <summary>Asks more members, e.g. players who joined since. Head coach only.</summary>
    [HttpPost("attendance-polls/{pollId:guid}/invitees")]
    [Authorize(AttendancePollPermissions.Manage)]
    public Task<AttendancePollDto> AddInviteesAsync(
        Guid pollId,
        AttendanceInviteesAddDto input,
        CancellationToken cancellationToken = default)
        => _attendancePollAppService.AddInviteesAsync(pollId, input, cancellationToken);

    /// <summary>Calls the game off. Head coach only.</summary>
    [HttpPost("attendance-polls/{pollId:guid}/cancel")]
    [Authorize(AttendancePollPermissions.Manage)]
    public Task CancelAsync(Guid pollId, CancellationToken cancellationToken = default)
        => _attendancePollAppService.CancelAsync(pollId, cancellationToken);
}
