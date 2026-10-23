using System;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.ScorePredictions;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace SquadForge.Services.ScorePredictions;

public interface IScorePredictionAppService : IApplicationService
{
    Task<PagedResultDto<MatchPredictionsDto>> GetListAsync(
        Guid teamId,
        ScorePredictionListInput input,
        CancellationToken cancellationToken = default
    );

    Task<MatchPredictionsDto> GetAsync(Guid teamId, Guid matchId, CancellationToken cancellationToken = default);

    Task<MatchPredictionsDto> SubmitAsync(
        Guid teamId,
        Guid matchId,
        ScorePredictionSubmitDto input,
        CancellationToken cancellationToken = default
    );

    Task<ScoreForecastDto> GetForecastAsync(Guid teamId, Guid matchId, CancellationToken cancellationToken = default);

    Task<ListResultDto<PredictionStandingDto>> GetLeaderboardAsync(Guid teamId, CancellationToken cancellationToken = default);
}
