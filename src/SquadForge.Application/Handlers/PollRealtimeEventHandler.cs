using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Etos.Polls;
using SquadForge.Realtime;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;

namespace SquadForge.Handlers;

/// <summary>Live poll lifecycle and turnout ("8 of 12 voted") for the team.</summary>
public class PollRealtimeEventHandler :
    IDistributedEventHandler<PollOpenedEto>,
    IDistributedEventHandler<PollBallotSubmittedEto>,
    IDistributedEventHandler<PollClosedEto>,
    ITransientDependency
{
    private readonly ISquadForgeRealtimeNotifier _notifier;

    public PollRealtimeEventHandler(ISquadForgeRealtimeNotifier notifier)
    {
        _notifier = notifier;
    }

    public Task HandleEventAsync(PollOpenedEto eventData)
    {
        return _notifier.NotifyTeamsAsync([eventData.TeamId], HubConstants.Methods.PollOpened, eventData);
    }

    public Task HandleEventAsync(PollBallotSubmittedEto eventData)
    {
        return _notifier.NotifyTeamsAsync([eventData.TeamId], HubConstants.Methods.PollBallotSubmitted, eventData);
    }

    public Task HandleEventAsync(PollClosedEto eventData)
    {
        return _notifier.NotifyTeamsAsync([eventData.TeamId], HubConstants.Methods.PollClosed, eventData);
    }
}
