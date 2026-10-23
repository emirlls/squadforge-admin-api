using System;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.Board;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace SquadForge.Services.Board;

public interface IBoardApplicationAppService : IApplicationService
{
    /// <returns>The listing with the current user's application.</returns>
    Task<BoardListingDto> ApplyAsync(
        Guid listingId,
        BoardApplyDto input,
        CancellationToken cancellationToken = default
    );

    Task WithdrawAsync(Guid listingId, CancellationToken cancellationToken = default);

    Task<ListResultDto<BoardApplicationDto>> GetListAsync(Guid listingId, CancellationToken cancellationToken = default);

    Task<BoardApplicationDto> DecideAsync(
        Guid applicationId,
        BoardDecisionDto input,
        CancellationToken cancellationToken = default
    );

    /// <summary>The listings the current user applied to, with their application, latest first.</summary>
    Task<PagedResultDto<BoardListingDto>> GetMineAsync(
        PagedResultRequestDto input,
        CancellationToken cancellationToken = default
    );
}
