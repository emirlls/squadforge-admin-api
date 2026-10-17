using System;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.Matches;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace SquadForge.Services.Matches;

public interface IMatchAppService : IApplicationService
{
    Task<MatchDto> CreateAsync(MatchCreateDto input, CancellationToken cancellationToken = default);

    Task<MatchInvitationPreviewDto> GetInvitationPreviewAsync(string token, CancellationToken cancellationToken = default);

    Task<MatchDto> AcceptInvitationAsync(
        string token,
        MatchInvitationAcceptDto input,
        CancellationToken cancellationToken = default
    );

    Task<MatchDto> RenewInvitationAsync(
        Guid id,
        MatchInvitationRenewDto input,
        CancellationToken cancellationToken = default
    );

    Task<MatchDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResultDto<MatchSummaryDto>> GetListAsync(MatchListInput input, CancellationToken cancellationToken = default);

    Task<MatchDto> UpdateDetailsAsync(
        Guid id,
        MatchDetailsUpdateDto input,
        CancellationToken cancellationToken = default
    );

    Task<MatchDto> SubmitTeamSheetAsync(
        Guid id,
        MatchTeamSheetSubmitDto input,
        CancellationToken cancellationToken = default
    );

    Task<MatchDto> SubmitResultAsync(
        Guid id,
        MatchResultSubmitDto input,
        CancellationToken cancellationToken = default
    );

    Task<MatchDto> ConfirmResultAsync(Guid id, CancellationToken cancellationToken = default);

    Task<MatchDto> CancelAsync(Guid id, MatchCancelDto input, CancellationToken cancellationToken = default);
}
