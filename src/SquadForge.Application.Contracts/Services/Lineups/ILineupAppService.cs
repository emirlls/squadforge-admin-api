using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.Lineups;
using Volo.Abp.Application.Services;

namespace SquadForge.Services.Lineups;

public interface ILineupAppService : IApplicationService
{
    Task<List<LineupSummaryDto>> GetListAsync(Guid teamId, CancellationToken cancellationToken = default);

    Task<LineupDto> GetAsync(Guid teamId, Guid lineupId, CancellationToken cancellationToken = default);

    Task<LineupDto> CreateAsync(Guid teamId, LineupCreateDto input, CancellationToken cancellationToken = default);

    Task<LineupDto> UpdateAsync(
        Guid teamId,
        Guid lineupId,
        LineupUpdateDto input,
        CancellationToken cancellationToken = default
    );

    Task<LineupDto> AssignSlotAsync(
        Guid teamId,
        Guid lineupId,
        int slotIndex,
        LineupSlotUpdateDto input,
        CancellationToken cancellationToken = default
    );

    Task DeleteAsync(Guid teamId, Guid lineupId, CancellationToken cancellationToken = default);

    Task<LineupSuggestionDto> SuggestAsync(
        Guid teamId,
        LineupSuggestionRequestDto input,
        CancellationToken cancellationToken = default
    );
}
