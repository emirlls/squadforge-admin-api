using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.Lineups;
using Volo.Abp.Domain.Repositories;

namespace SquadForge.Repositories.Lineups;

public interface ILineupRepository : IRepository<Lineup, Guid>
{
    Task<List<Lineup>> GetListByTeamAsync(
        Guid teamId,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    );

    Task<List<Lineup>> GetListContainingMemberAsync(
        Guid teamId,
        Guid memberId,
        CancellationToken cancellationToken = default
    );
}
