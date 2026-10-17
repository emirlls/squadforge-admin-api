using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Dtos.Statistics;
using SquadForge.Permissions.Statistics;
using SquadForge.Services.Statistics;
using Volo.Abp;

namespace SquadForge.Controllers.Statistics;

[Authorize]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix)]
public class StatisticsController : SquadForgeController, IStatisticsAppService
{
    private readonly IStatisticsAppService _statisticsAppService;

    public StatisticsController(IStatisticsAppService statisticsAppService)
    {
        _statisticsAppService = statisticsAppService;
    }

    /// <summary>Record, form, award leaders and per-player statistics of a team.</summary>
    [HttpGet("teams/{teamId:guid}/statistics")]
    [Authorize(StatisticsPermissions.Default)]
    public Task<TeamStatisticsDto> GetTeamStatisticsAsync(Guid teamId, CancellationToken cancellationToken = default)
        => _statisticsAppService.GetTeamStatisticsAsync(teamId, cancellationToken);

    /// <summary>Both sides of a match: team sheets, strength, awards and player ratings from the post-match polls.</summary>
    [HttpGet("matches/{matchId:guid}/statistics")]
    [Authorize(StatisticsPermissions.Default)]
    public Task<MatchStatisticsDto> GetMatchStatisticsAsync(Guid matchId, CancellationToken cancellationToken = default)
        => _statisticsAppService.GetMatchStatisticsAsync(matchId, cancellationToken);
}
