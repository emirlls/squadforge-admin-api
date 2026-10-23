using System;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.Board;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace SquadForge.Services.Board;

public interface IBoardListingAppService : IApplicationService
{
    /// <summary>Open listings in the current user's city; requires following the board.</summary>
    Task<PagedResultDto<BoardListingDto>> GetFeedAsync(
        PagedResultRequestDto input,
        CancellationToken cancellationToken = default
    );

    Task<BoardListingDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResultDto<BoardListingDto>> GetTeamListAsync(
        Guid teamId,
        PagedResultRequestDto input,
        CancellationToken cancellationToken = default
    );

    Task<BoardListingDto> PublishAsync(
        Guid teamId,
        BoardListingCreateDto input,
        CancellationToken cancellationToken = default
    );

    Task<BoardListingDto> CloseAsync(Guid id, CancellationToken cancellationToken = default);
}
