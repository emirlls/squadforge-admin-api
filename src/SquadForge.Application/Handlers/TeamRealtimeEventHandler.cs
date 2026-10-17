using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Etos.Lineups;
using SquadForge.Etos.Teams;
using SquadForge.Realtime;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;

namespace SquadForge.Handlers;

/// <summary>Keeps every open team screen live: roster, profile and lineup changes.</summary>
public class TeamRealtimeEventHandler :
    IDistributedEventHandler<TeamUpdatedEto>,
    IDistributedEventHandler<TeamMemberJoinedEto>,
    IDistributedEventHandler<TeamMemberLeftEto>,
    IDistributedEventHandler<LineupChangedEto>,
    ITransientDependency
{
    private readonly ISquadForgeRealtimeNotifier _notifier;

    public TeamRealtimeEventHandler(ISquadForgeRealtimeNotifier notifier)
    {
        _notifier = notifier;
    }

    public Task HandleEventAsync(TeamUpdatedEto eventData)
    {
        return _notifier.NotifyTeamsAsync([eventData.TeamId], HubConstants.Methods.TeamUpdated, eventData);
    }

    public Task HandleEventAsync(TeamMemberJoinedEto eventData)
    {
        return _notifier.NotifyTeamsAsync([eventData.TeamId], HubConstants.Methods.MemberJoined, eventData);
    }

    public async Task HandleEventAsync(TeamMemberLeftEto eventData)
    {
        await _notifier.NotifyTeamsAsync([eventData.TeamId], HubConstants.Methods.MemberLeft, eventData);

        // The leaver is no longer in the team group, tell them directly (e.g. "you were released").
        await _notifier.NotifyUserAsync(eventData.UserId, HubConstants.Methods.MemberLeft, eventData);
    }

    public Task HandleEventAsync(LineupChangedEto eventData)
    {
        return _notifier.NotifyTeamsAsync([eventData.TeamId], HubConstants.Methods.LineupChanged, eventData);
    }
}
