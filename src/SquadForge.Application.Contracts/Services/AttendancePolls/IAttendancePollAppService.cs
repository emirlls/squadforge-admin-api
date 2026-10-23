using System;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.AttendancePolls;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace SquadForge.Services.AttendancePolls;

public interface IAttendancePollAppService : IApplicationService
{
    Task<AttendancePollDto> CreateAsync(
        Guid teamId,
        AttendancePollCreateDto input,
        CancellationToken cancellationToken = default
    );

    Task<PagedResultDto<AttendancePollSummaryDto>> GetListAsync(
        Guid teamId,
        AttendancePollListInput input,
        CancellationToken cancellationToken = default
    );

    Task<AttendancePollDto> GetAsync(Guid pollId, CancellationToken cancellationToken = default);

    Task<AttendancePollDto> RespondAsync(
        Guid pollId,
        AttendanceRespondDto input,
        CancellationToken cancellationToken = default
    );

    Task<AttendancePollDto> AddInviteesAsync(
        Guid pollId,
        AttendanceInviteesAddDto input,
        CancellationToken cancellationToken = default
    );

    Task CancelAsync(Guid pollId, CancellationToken cancellationToken = default);
}
