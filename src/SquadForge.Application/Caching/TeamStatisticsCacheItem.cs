using SquadForge.Constants;
using SquadForge.Dtos.Statistics;
using Volo.Abp.Caching;

namespace SquadForge.Caching;

[CacheName(CacheConstants.TeamStatistics.CacheName)]
public class TeamStatisticsCacheItem
{
    public TeamStatisticsDto Statistics { get; set; } = default!;
}
