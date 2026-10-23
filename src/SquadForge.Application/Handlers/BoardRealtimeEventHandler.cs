using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Etos.Board;
using SquadForge.Realtime;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;

namespace SquadForge.Handlers;

/// <summary>
/// Tells the team a new application arrived (its head coach refreshes the list) and tells the applicant, and only
/// them, the head coach's decision.
/// </summary>
public class BoardRealtimeEventHandler :
    IDistributedEventHandler<BoardApplicationSubmittedEto>,
    IDistributedEventHandler<BoardApplicationDecidedEto>,
    ITransientDependency
{
    private readonly ISquadForgeRealtimeNotifier _notifier;

    public BoardRealtimeEventHandler(ISquadForgeRealtimeNotifier notifier)
    {
        _notifier = notifier;
    }

    public Task HandleEventAsync(BoardApplicationSubmittedEto eventData)
    {
        return _notifier.NotifyTeamsAsync([eventData.TeamId], HubConstants.Methods.BoardApplicationSubmitted, eventData);
    }

    public Task HandleEventAsync(BoardApplicationDecidedEto eventData)
    {
        return _notifier.NotifyUserAsync(eventData.ApplicantUserId, HubConstants.Methods.BoardApplicationDecided, eventData);
    }
}
