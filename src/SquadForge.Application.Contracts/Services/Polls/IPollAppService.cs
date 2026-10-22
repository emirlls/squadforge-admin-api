using System;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.Polls;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace SquadForge.Services.Polls;

public interface IPollAppService : IApplicationService
{
    Task<PollDto> CreateSkillAssessmentAsync(
        Guid teamId,
        SkillAssessmentPollCreateDto input,
        CancellationToken cancellationToken = default
    );

    Task<PollDto> CreateMatchReviewAsync(
        Guid matchId,
        MatchReviewPollCreateDto input,
        CancellationToken cancellationToken = default
    );

    Task<PagedResultDto<PollSummaryDto>> GetListAsync(
        Guid teamId,
        PollListInput input,
        CancellationToken cancellationToken = default
    );

    Task<PollDto> GetAsync(Guid pollId, CancellationToken cancellationToken = default);

    Task<PollDto> SubmitBallotAsync(
        Guid pollId,
        PollBallotSubmitDto input,
        CancellationToken cancellationToken = default
    );

    Task<PollDto> ExtendDeadlineAsync(
        Guid pollId,
        PollDeadlineUpdateDto input,
        CancellationToken cancellationToken = default
    );

    Task<PollDto> AddCandidatesAsync(
        Guid pollId,
        PollCandidatesAddDto input,
        CancellationToken cancellationToken = default
    );

    Task<PollResultDto> CloseAsync(Guid pollId, CancellationToken cancellationToken = default);

    Task CancelAsync(Guid pollId, CancellationToken cancellationToken = default);

    Task<PollResultDto> GetResultsAsync(Guid pollId, CancellationToken cancellationToken = default);
}
