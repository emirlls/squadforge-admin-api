using System.Threading.Tasks;
using SquadForge.Etos.Teams;
using SquadForge.Repositories.Lineups;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Uow;

namespace SquadForge.Handlers;

/// <summary>
/// Lineups are a separate aggregate, so a player leaving the team is removed from them eventually,
/// in reaction to the event rather than in the same transaction.
/// </summary>
public class LineupMemberCleanupHandler : IDistributedEventHandler<TeamMemberLeftEto>, ITransientDependency
{
    private readonly ILineupRepository _lineupRepository;

    public LineupMemberCleanupHandler(ILineupRepository lineupRepository)
    {
        _lineupRepository = lineupRepository;
    }

    [UnitOfWork]
    public virtual async Task HandleEventAsync(TeamMemberLeftEto eventData)
    {
        var lineups = await _lineupRepository.GetListContainingMemberAsync(eventData.TeamId, eventData.MemberId);
        if (lineups.Count == 0)
        {
            return;
        }

        foreach (var lineup in lineups)
        {
            lineup.RemovePlayer(eventData.MemberId);
        }

        await _lineupRepository.UpdateManyAsync(lineups);
    }
}
