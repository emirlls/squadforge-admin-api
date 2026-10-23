using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Etos.ScorePredictions;
using SquadForge.Realtime;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;

namespace SquadForge.Handlers;

/// <summary>Keeps the team's predictions screen live: new guesses and the points once a result is official.</summary>
public class ScorePredictionRealtimeEventHandler :
    IDistributedEventHandler<ScorePredictionSubmittedEto>,
    IDistributedEventHandler<ScorePredictionsSettledEto>,
    ITransientDependency
{
    private readonly ISquadForgeRealtimeNotifier _notifier;

    public ScorePredictionRealtimeEventHandler(ISquadForgeRealtimeNotifier notifier)
    {
        _notifier = notifier;
    }

    public Task HandleEventAsync(ScorePredictionSubmittedEto eventData)
    {
        return _notifier.NotifyTeamsAsync([eventData.TeamId], HubConstants.Methods.ScorePredictionSubmitted, eventData);
    }

    public Task HandleEventAsync(ScorePredictionsSettledEto eventData)
    {
        return _notifier.NotifyTeamsAsync(eventData.TeamIds, HubConstants.Methods.ScorePredictionsSettled, eventData);
    }
}
