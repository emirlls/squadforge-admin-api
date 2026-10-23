using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Etos.AttendancePolls;
using SquadForge.Realtime;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;

namespace SquadForge.Handlers;

/// <summary>Keeps the team's "who is coming?" screens live: new polls, answers, invitees and cancellations.</summary>
public class AttendancePollRealtimeEventHandler :
    IDistributedEventHandler<AttendancePollOpenedEto>,
    IDistributedEventHandler<AttendanceRespondedEto>,
    IDistributedEventHandler<AttendancePollUpdatedEto>,
    ITransientDependency
{
    private readonly ISquadForgeRealtimeNotifier _notifier;

    public AttendancePollRealtimeEventHandler(ISquadForgeRealtimeNotifier notifier)
    {
        _notifier = notifier;
    }

    public Task HandleEventAsync(AttendancePollOpenedEto eventData)
    {
        return _notifier.NotifyTeamsAsync([eventData.TeamId], HubConstants.Methods.AttendancePollOpened, eventData);
    }

    public Task HandleEventAsync(AttendanceRespondedEto eventData)
    {
        return _notifier.NotifyTeamsAsync([eventData.TeamId], HubConstants.Methods.AttendanceResponded, eventData);
    }

    public Task HandleEventAsync(AttendancePollUpdatedEto eventData)
    {
        return _notifier.NotifyTeamsAsync([eventData.TeamId], HubConstants.Methods.AttendancePollUpdated, eventData);
    }
}
