using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.Teams;
using Volo.Abp.Domain.Repositories;

namespace SquadForge.Repositories.Teams;

public interface ITeamRepository : IRepository<Team, Guid>
{
    Task<List<Team>> GetListByMemberUserIdAsync(
        Guid userId,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    );

    Task<List<Team>> GetListByIdsAsync(
        IEnumerable<Guid> ids,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    );

    /// <summary>Admin listing; <paramref name="filter"/> searches name and short name case-insensitively.</summary>
    Task<List<Team>> GetPagedListAsync(
        string? filter,
        int skipCount,
        int maxResultCount,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    );

    Task<long> GetCountAsync(
        string? filter,
        CancellationToken cancellationToken = default
    );

    Task<int> CountCoachedByUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    );

    Task<bool> IsMemberAsync(
        Guid teamId,
        Guid userId,
        CancellationToken cancellationToken = default
    );
}
