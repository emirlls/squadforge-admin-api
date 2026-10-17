using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.Polls;
using SquadForge.Models.Polls;
using Volo.Abp.Domain.Repositories;

namespace SquadForge.Repositories.Polls;

public interface IPollBallotRepository : IRepository<PollBallot, Guid>
{
    Task<PollBallot?> FindByVoterAsync(
        Guid pollId,
        Guid voterUserId,
        bool includeDetails = true,
        CancellationToken cancellationToken = default
    );

    Task<int> CountByPollAsync(
        Guid pollId,
        CancellationToken cancellationToken = default
    );

    Task<Dictionary<Guid, int>> CountByPollsAsync(
        IEnumerable<Guid> pollIds,
        CancellationToken cancellationToken = default
    );

    Task<List<Guid>> GetVotedPollIdsAsync(
        IEnumerable<Guid> pollIds,
        Guid voterUserId,
        CancellationToken cancellationToken = default
    );

    /// <summary>Votes grouped by question and candidate, aggregated in the database.</summary>
    Task<List<PollAnswerTally>> GetAnswerTalliesAsync(
        Guid pollId,
        CancellationToken cancellationToken = default
    );
}
