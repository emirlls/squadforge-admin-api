using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.AttendancePolls;
using Volo.Abp.Domain.Repositories;

namespace SquadForge.Repositories.AttendancePolls;

public interface IAttendanceResponseRepository : IRepository<AttendanceResponse, Guid>
{
    Task<AttendanceResponse?> FindByMemberAsync(
        Guid pollId,
        Guid teamMemberId,
        CancellationToken cancellationToken = default
    );

    Task<List<AttendanceResponse>> GetListByPollsAsync(
        IEnumerable<Guid> pollIds,
        CancellationToken cancellationToken = default
    );
}
