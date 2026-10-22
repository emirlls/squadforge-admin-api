using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Dtos.Polls;
using SquadForge.Permissions.Polls;
using SquadForge.Services.Polls;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace SquadForge.Controllers.Polls;

[Authorize]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix)]
public class PollController : SquadForgeController, IPollAppService
{
    private readonly IPollAppService _pollAppService;

    public PollController(IPollAppService pollAppService)
    {
        _pollAppService = pollAppService;
    }

    /// <summary>Opens a skill rating vote (pace, passing, finishing ...) for selected players. Head coach only.</summary>
    [HttpPost("teams/{teamId:guid}/polls/skill-assessments")]
    [Authorize(PollPermissions.Create)]
    public Task<PollDto> CreateSkillAssessmentAsync(
        Guid teamId,
        SkillAssessmentPollCreateDto input,
        CancellationToken cancellationToken = default)
        => _pollAppService.CreateSkillAssessmentAsync(teamId, input, cancellationToken);

    /// <summary>Opens a post-match survey (man of the match, fastest, most ambitious ...) for your side. Head coach only.</summary>
    [HttpPost("matches/{matchId:guid}/polls")]
    [Authorize(PollPermissions.Create)]
    public Task<PollDto> CreateMatchReviewAsync(
        Guid matchId,
        MatchReviewPollCreateDto input,
        CancellationToken cancellationToken = default)
        => _pollAppService.CreateMatchReviewAsync(matchId, input, cancellationToken);

    /// <summary>The team's polls, newest first.</summary>
    [HttpGet("teams/{teamId:guid}/polls")]
    [Authorize(PollPermissions.Default)]
    public Task<PagedResultDto<PollSummaryDto>> GetListAsync(
        Guid teamId,
        [FromQuery] PollListInput input,
        CancellationToken cancellationToken = default)
        => _pollAppService.GetListAsync(teamId, input, cancellationToken);

    /// <summary>Questions, candidates, turnout and the caller's own ballot.</summary>
    [HttpGet("polls/{pollId:guid}")]
    [Authorize(PollPermissions.Default)]
    public Task<PollDto> GetAsync(Guid pollId, CancellationToken cancellationToken = default)
        => _pollAppService.GetAsync(pollId, cancellationToken);

    /// <summary>Casts or replaces the caller's ballot while the poll is open.</summary>
    [HttpPut("polls/{pollId:guid}/ballot")]
    [Authorize(PollPermissions.Vote)]
    public Task<PollDto> SubmitBallotAsync(
        Guid pollId,
        PollBallotSubmitDto input,
        CancellationToken cancellationToken = default)
        => _pollAppService.SubmitBallotAsync(pollId, input, cancellationToken);

    /// <summary>Gives voters more time. Head coach only.</summary>
    [HttpPut("polls/{pollId:guid}/deadline")]
    [Authorize(PollPermissions.Manage)]
    public Task<PollDto> ExtendDeadlineAsync(
        Guid pollId,
        PollDeadlineUpdateDto input,
        CancellationToken cancellationToken = default)
        => _pollAppService.ExtendDeadlineAsync(pollId, input, cancellationToken);

    /// <summary>Adds squad members to an open poll, e.g. players who joined after it opened. Head coach only.</summary>
    [HttpPost("polls/{pollId:guid}/candidates")]
    [Authorize(PollPermissions.Manage)]
    public Task<PollDto> AddCandidatesAsync(
        Guid pollId,
        PollCandidatesAddDto input,
        CancellationToken cancellationToken = default)
        => _pollAppService.AddCandidatesAsync(pollId, input, cancellationToken);

    /// <summary>Closes the poll now and publishes the results. Head coach only.</summary>
    [HttpPost("polls/{pollId:guid}/close")]
    [Authorize(PollPermissions.Manage)]
    public Task<PollResultDto> CloseAsync(Guid pollId, CancellationToken cancellationToken = default)
        => _pollAppService.CloseAsync(pollId, cancellationToken);

    /// <summary>Cancels the poll without results. Head coach only.</summary>
    [HttpPost("polls/{pollId:guid}/cancel")]
    [Authorize(PollPermissions.Manage)]
    public Task CancelAsync(Guid pollId, CancellationToken cancellationToken = default)
        => _pollAppService.CancelAsync(pollId, cancellationToken);

    /// <summary>Results of a closed poll: winners, vote counts and average scores.</summary>
    [HttpGet("polls/{pollId:guid}/results")]
    [Authorize(PollPermissions.Default)]
    public Task<PollResultDto> GetResultsAsync(Guid pollId, CancellationToken cancellationToken = default)
        => _pollAppService.GetResultsAsync(pollId, cancellationToken);
}
