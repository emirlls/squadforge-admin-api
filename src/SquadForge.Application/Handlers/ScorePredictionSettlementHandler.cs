using System.Linq;
using System.Threading.Tasks;
using SquadForge.Etos.Matches;
using SquadForge.Etos.ScorePredictions;
using SquadForge.Managers.ScorePredictions;
using SquadForge.Repositories.Matches;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Uow;

namespace SquadForge.Handlers;

/// <summary>Predictions are a separate aggregate, so they earn their points in reaction to the official result.</summary>
public class ScorePredictionSettlementHandler : IDistributedEventHandler<MatchCompletedEto>, ITransientDependency
{
    private readonly IMatchRepository _matchRepository;
    private readonly ScorePredictionManager _predictionManager;
    private readonly IDistributedEventBus _distributedEventBus;

    public ScorePredictionSettlementHandler(
        IMatchRepository matchRepository,
        ScorePredictionManager predictionManager,
        IDistributedEventBus distributedEventBus)
    {
        _matchRepository = matchRepository;
        _predictionManager = predictionManager;
        _distributedEventBus = distributedEventBus;
    }

    [UnitOfWork]
    public virtual async Task HandleEventAsync(MatchCompletedEto eventData)
    {
        var match = await _matchRepository.GetAsync(eventData.MatchId, includeDetails: false);
        var predictions = await _predictionManager.SettleAsync(match);
        if (predictions.Count == 0)
        {
            return;
        }

        await _distributedEventBus.PublishAsync(new ScorePredictionsSettledEto
        {
            MatchId = match.Id,
            TeamIds = predictions.Select(p => p.TeamId).Distinct().ToList()
        });
    }
}
