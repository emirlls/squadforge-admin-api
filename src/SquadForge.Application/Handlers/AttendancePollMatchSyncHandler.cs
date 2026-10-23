using System;
using System.Threading.Tasks;
using SquadForge.Etos.Matches;
using SquadForge.Managers.AttendancePolls;
using SquadForge.Repositories.AttendancePolls;
using SquadForge.Repositories.Matches;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Uow;

namespace SquadForge.Handlers;

/// <summary>
/// Attendance polls are a separate aggregate, so a match poll follows its match eventually: a new kick-off time
/// moves it and a called-off match closes it.
/// </summary>
public class AttendancePollMatchSyncHandler :
    IDistributedEventHandler<MatchUpdatedEto>,
    IDistributedEventHandler<MatchCancelledEto>,
    ITransientDependency
{
    private readonly IAttendancePollRepository _pollRepository;
    private readonly IMatchRepository _matchRepository;
    private readonly AttendancePollManager _pollManager;

    public AttendancePollMatchSyncHandler(
        IAttendancePollRepository pollRepository,
        IMatchRepository matchRepository,
        AttendancePollManager pollManager)
    {
        _pollRepository = pollRepository;
        _matchRepository = matchRepository;
        _pollManager = pollManager;
    }

    [UnitOfWork]
    public virtual Task HandleEventAsync(MatchUpdatedEto eventData) => SyncAsync(eventData.MatchId);

    [UnitOfWork]
    public virtual Task HandleEventAsync(MatchCancelledEto eventData) => SyncAsync(eventData.MatchId);

    private async Task SyncAsync(Guid matchId)
    {
        var polls = await _pollRepository.GetActiveListByMatchAsync(matchId);
        if (polls.Count == 0)
        {
            return;
        }

        var match = await _matchRepository.FindAsync(matchId, includeDetails: false);
        if (match is null)
        {
            return;
        }

        foreach (var poll in polls)
        {
            _pollManager.SyncWithMatch(poll, match);
        }

        await _pollRepository.UpdateManyAsync(polls);
    }
}
