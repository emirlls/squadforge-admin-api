using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.AttendancePolls;
using SquadForge.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.Repositories.AttendancePolls;

public class EfCoreAttendanceResponseRepository
    : EfCoreRepository<ISquadForgeDbContext, AttendanceResponse, Guid>, IAttendanceResponseRepository
{
    public EfCoreAttendanceResponseRepository(IDbContextProvider<ISquadForgeDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<AttendanceResponse?> FindByMemberAsync(
        Guid pollId,
        Guid teamMemberId,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(r => r.PollId == pollId && r.TeamMemberId == teamMemberId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<AttendanceResponse>> GetListByPollsAsync(
        IEnumerable<Guid> pollIds,
        CancellationToken cancellationToken = default
    )
    {
        var ids = pollIds.ToList();
        return await (await GetQueryableAsync())
            .Where(r => ids.Contains(r.PollId))
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
