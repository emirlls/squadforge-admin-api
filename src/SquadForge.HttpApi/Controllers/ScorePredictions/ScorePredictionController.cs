using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Dtos.ScorePredictions;
using SquadForge.Permissions.ScorePredictions;
using SquadForge.Services.ScorePredictions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace SquadForge.Controllers.ScorePredictions;

[Authorize]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix)]
public class ScorePredictionController : SquadForgeController, IScorePredictionAppService
{
    private readonly IScorePredictionAppService _scorePredictionAppService;

    public ScorePredictionController(IScorePredictionAppService scorePredictionAppService)
    {
        _scorePredictionAppService = scorePredictionAppService;
    }

    /// <summary>The team's upcoming or finished matches with every teammate's prediction.</summary>
    [HttpGet("teams/{teamId:guid}/score-predictions")]
    [Authorize(ScorePredictionPermissions.Default)]
    public Task<PagedResultDto<MatchPredictionsDto>> GetListAsync(
        Guid teamId,
        [FromQuery] ScorePredictionListInput input,
        CancellationToken cancellationToken = default)
        => _scorePredictionAppService.GetListAsync(teamId, input, cancellationToken);

    /// <summary>The team's members ranked by prediction points.</summary>
    [HttpGet("teams/{teamId:guid}/score-predictions/leaderboard")]
    [Authorize(ScorePredictionPermissions.Default)]
    public Task<ListResultDto<PredictionStandingDto>> GetLeaderboardAsync(
        Guid teamId,
        CancellationToken cancellationToken = default)
        => _scorePredictionAppService.GetLeaderboardAsync(teamId, cancellationToken);

    /// <summary>Every teammate's prediction for one match.</summary>
    [HttpGet("teams/{teamId:guid}/matches/{matchId:guid}/score-predictions")]
    [Authorize(ScorePredictionPermissions.Default)]
    public Task<MatchPredictionsDto> GetAsync(Guid teamId, Guid matchId, CancellationToken cancellationToken = default)
        => _scorePredictionAppService.GetAsync(teamId, matchId, cancellationToken);

    /// <summary>Predicts the score (home - away) or changes the prediction until kick-off.</summary>
    [HttpPut("teams/{teamId:guid}/matches/{matchId:guid}/score-predictions/mine")]
    [Authorize(ScorePredictionPermissions.Predict)]
    public Task<MatchPredictionsDto> SubmitAsync(
        Guid teamId,
        Guid matchId,
        ScorePredictionSubmitDto input,
        CancellationToken cancellationToken = default)
        => _scorePredictionAppService.SubmitAsync(teamId, matchId, input, cancellationToken);

    /// <summary>The computer's forecast from both teams' form, squad ratings and earlier meetings.</summary>
    [HttpGet("teams/{teamId:guid}/matches/{matchId:guid}/forecast")]
    [Authorize(ScorePredictionPermissions.Default)]
    public Task<ScoreForecastDto> GetForecastAsync(Guid teamId, Guid matchId, CancellationToken cancellationToken = default)
        => _scorePredictionAppService.GetForecastAsync(teamId, matchId, cancellationToken);
}
