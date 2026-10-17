using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Etos.Matches;
using SquadForge.Realtime;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;

namespace SquadForge.Handlers;

/// <summary>Both squads see fixture changes instantly: accepted challenge, new kick-off time, score, cancellation.</summary>
public class MatchRealtimeEventHandler :
    IDistributedEventHandler<MatchScheduledEto>,
    IDistributedEventHandler<MatchUpdatedEto>,
    IDistributedEventHandler<MatchResultProposedEto>,
    IDistributedEventHandler<MatchCompletedEto>,
    IDistributedEventHandler<MatchCancelledEto>,
    ITransientDependency
{
    private readonly ISquadForgeRealtimeNotifier _notifier;

    public MatchRealtimeEventHandler(ISquadForgeRealtimeNotifier notifier)
    {
        _notifier = notifier;
    }

    public Task HandleEventAsync(MatchScheduledEto eventData)
    {
        return NotifyBothTeamsAsync(eventData.HomeTeamId, eventData.AwayTeamId, HubConstants.Methods.MatchScheduled, eventData);
    }

    public Task HandleEventAsync(MatchUpdatedEto eventData)
    {
        return NotifyBothTeamsAsync(eventData.HomeTeamId, eventData.AwayTeamId, HubConstants.Methods.MatchUpdated, eventData);
    }

    public Task HandleEventAsync(MatchResultProposedEto eventData)
    {
        return NotifyBothTeamsAsync(eventData.HomeTeamId, eventData.AwayTeamId, HubConstants.Methods.MatchResultProposed, eventData);
    }

    public Task HandleEventAsync(MatchCompletedEto eventData)
    {
        return NotifyBothTeamsAsync(eventData.HomeTeamId, eventData.AwayTeamId, HubConstants.Methods.MatchCompleted, eventData);
    }

    public Task HandleEventAsync(MatchCancelledEto eventData)
    {
        return NotifyBothTeamsAsync(eventData.HomeTeamId, eventData.AwayTeamId, HubConstants.Methods.MatchCancelled, eventData);
    }

    private Task NotifyBothTeamsAsync(Guid homeTeamId, Guid? awayTeamId, string method, object payload)
    {
        IReadOnlyCollection<Guid> teamIds = awayTeamId.HasValue ? [homeTeamId, awayTeamId.Value] : [homeTeamId];
        return _notifier.NotifyTeamsAsync(teamIds.Distinct().ToList(), method, payload);
    }
}
