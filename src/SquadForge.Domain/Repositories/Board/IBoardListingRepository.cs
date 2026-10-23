using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.Board;
using Volo.Abp.Domain.Repositories;

namespace SquadForge.Repositories.Board;

public interface IBoardListingRepository : IRepository<BoardListing, Guid>
{
    /// <summary>
    /// Open listings in the city of teams that still exist, soonest game first (listings without a time last).
    /// </summary>
    /// <param name="excludedTeamIds">The viewer's own teams, whose calls they do not need to see.</param>
    Task<List<BoardListing>> GetOpenListByCityAsync(
        int cityCode,
        DateTime now,
        IReadOnlyCollection<Guid> excludedTeamIds,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        CancellationToken cancellationToken = default
    );

    Task<long> GetOpenCountByCityAsync(
        int cityCode,
        DateTime now,
        IReadOnlyCollection<Guid> excludedTeamIds,
        CancellationToken cancellationToken = default
    );

    /// <summary>All listings of the team, latest first.</summary>
    Task<List<BoardListing>> GetListByTeamAsync(
        Guid teamId,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        CancellationToken cancellationToken = default
    );

    Task<long> GetCountByTeamAsync(Guid teamId, CancellationToken cancellationToken = default);

    Task<int> GetOpenCountByTeamAsync(Guid teamId, DateTime now, CancellationToken cancellationToken = default);
}
