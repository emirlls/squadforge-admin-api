using System.Threading.Tasks;
using SquadForge.Caching;
using SquadForge.Etos.Matches;
using SquadForge.Etos.Polls;
using SquadForge.Etos.Teams;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;

namespace SquadForge.Handlers;

/// <summary>Drops cached team statistics whenever something they are computed from changes.</summary>
public class TeamStatisticsCacheInvalidationHandler :
    IDistributedEventHandler<MatchCompletedEto>,
    IDistributedEventHandler<PollClosedEto>,
    IDistributedEventHandler<TeamUpdatedEto>,
    IDistributedEventHandler<TeamMemberJoinedEto>,
    IDistributedEventHandler<TeamMemberLeftEto>,
    ITransientDependency
{
    private readonly TeamStatisticsCache _cache;

    public TeamStatisticsCacheInvalidationHandler(TeamStatisticsCache cache)
    {
        _cache = cache;
    }

    public async Task HandleEventAsync(MatchCompletedEto eventData)
    {
        await _cache.InvalidateAsync(eventData.HomeTeamId);
        await _cache.InvalidateAsync(eventData.AwayTeamId);
    }

    public Task HandleEventAsync(PollClosedEto eventData) => _cache.InvalidateAsync(eventData.TeamId);

    public Task HandleEventAsync(TeamUpdatedEto eventData) => _cache.InvalidateAsync(eventData.TeamId);

    public Task HandleEventAsync(TeamMemberJoinedEto eventData) => _cache.InvalidateAsync(eventData.TeamId);

    public Task HandleEventAsync(TeamMemberLeftEto eventData) => _cache.InvalidateAsync(eventData.TeamId);
}
