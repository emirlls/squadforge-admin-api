using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.Teams;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;

namespace SquadForge.Services.Teams;

public interface ITeamAppService : IApplicationService
{
    Task<TeamDto> CreateAsync(TeamCreateDto input, CancellationToken cancellationToken = default);

    Task<TeamDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<TeamSummaryDto>> GetMyTeamsAsync(CancellationToken cancellationToken = default);

    Task<PagedResultDto<TeamSummaryDto>> GetAllAsync(TeamAdminListInput input, CancellationToken cancellationToken = default);

    Task<TeamDto> UpdateAsync(Guid id, TeamUpdateDto input, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TeamDto> UploadLogoAsync(Guid id, IRemoteStreamContent file, CancellationToken cancellationToken = default);

    Task DeleteLogoAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IRemoteStreamContent> GetLogoAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TeamMemberDto> UpdateMemberAsync(
        Guid id,
        Guid memberId,
        TeamMemberUpdateDto input,
        CancellationToken cancellationToken = default
    );

    Task RemoveMemberAsync(Guid id, Guid memberId, CancellationToken cancellationToken = default);

    Task LeaveAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TeamDto> TransferHeadCoachAsync(Guid id, Guid memberId, CancellationToken cancellationToken = default);
}
