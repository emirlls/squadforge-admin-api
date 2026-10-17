using System;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.Statistics;
using Volo.Abp.Application.Services;

namespace SquadForge.Services.Statistics;

public interface IStatisticsAppService : IApplicationService
{
    Task<TeamStatisticsDto> GetTeamStatisticsAsync(Guid teamId, CancellationToken cancellationToken = default);

    Task<MatchStatisticsDto> GetMatchStatisticsAsync(Guid matchId, CancellationToken cancellationToken = default);
}
