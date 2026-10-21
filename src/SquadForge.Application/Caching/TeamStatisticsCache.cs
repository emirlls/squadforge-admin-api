using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using SquadForge.Constants;
using SquadForge.Dtos.Statistics;
using Volo.Abp.Caching;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Localization;

namespace SquadForge.Caching;

/// <summary>
/// Team statistics are read far more often than they change (only when a match or poll is settled),
/// so they live in the distributed cache (Redis) per team and UI culture until an event invalidates them.
/// </summary>
public class TeamStatisticsCache : ITransientDependency
{
    private readonly IDistributedCache<TeamStatisticsCacheItem> _cache;
    private readonly AbpLocalizationOptions _localizationOptions;

    public TeamStatisticsCache(
        IDistributedCache<TeamStatisticsCacheItem> cache,
        IOptions<AbpLocalizationOptions> localizationOptions
    )
    {
        _cache = cache;
        _localizationOptions = localizationOptions.Value;
    }

    public async Task<TeamStatisticsDto> GetOrAddAsync(
        Guid teamId,
        Func<Task<TeamStatisticsDto>> factory,
        CancellationToken cancellationToken = default
    )
    {
        var item = await _cache.GetOrAddAsync(
            GetKey(teamId, CultureInfo.CurrentUICulture.Name),
            async () => new TeamStatisticsCacheItem { Statistics = await factory() },
            () => new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(CacheConstants.TeamStatistics.AbsoluteExpirationMinutes)
            },
            token: cancellationToken
        );

        return item!.Statistics;
    }

    public Task InvalidateAsync(Guid teamId)
    {
        return _cache.RemoveManyAsync(GetCultureNames().Select(culture => GetKey(teamId, culture)));
    }

    private IEnumerable<string> GetCultureNames()
    {
        return _localizationOptions.Languages
            .Select(language => language.UiCultureName)
            .Append(CultureInfo.CurrentUICulture.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase);
    }

    private static string GetKey(Guid teamId, string cultureName) => $"{teamId:N}:{cultureName}";
}
