using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.Polls;
using SquadForge.EntityFrameworkCore;
using SquadForge.Extensions;
using SquadForge.Models.Polls;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.Repositories.Polls;

public class EfCorePollBallotRepository : EfCoreRepository<ISquadForgeDbContext, PollBallot, Guid>, IPollBallotRepository
{
    public EfCorePollBallotRepository(IDbContextProvider<ISquadForgeDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public override async Task<IQueryable<PollBallot>> WithDetailsAsync()
    {
        return (await GetQueryableAsync()).IncludeDetails();
    }

    public async Task<PollBallot?> FindByVoterAsync(
        Guid pollId,
        Guid voterUserId,
        bool includeDetails = true,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .IncludeDetails(includeDetails)
            .FirstOrDefaultAsync(b => b.PollId == pollId && b.VoterUserId == voterUserId, GetCancellationToken(cancellationToken));
    }

    public async Task<int> CountByPollAsync(Guid pollId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .CountAsync(b => b.PollId == pollId, GetCancellationToken(cancellationToken));
    }

    public async Task<Dictionary<Guid, int>> CountByPollsAsync(
        IEnumerable<Guid> pollIds,
        CancellationToken cancellationToken = default
    )
    {
        var ids = pollIds.ToList();
        return await (await GetQueryableAsync())
            .Where(b => ids.Contains(b.PollId))
            .GroupBy(b => b.PollId)
            .Select(g => new { PollId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.PollId, x => x.Count, GetCancellationToken(cancellationToken));
    }

    public async Task<List<Guid>> GetVotedPollIdsAsync(
        IEnumerable<Guid> pollIds,
        Guid voterUserId,
        CancellationToken cancellationToken = default
    )
    {
        var ids = pollIds.ToList();
        return await (await GetQueryableAsync())
            .Where(b => ids.Contains(b.PollId) && b.VoterUserId == voterUserId)
            .Select(b => b.PollId)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<PollAnswerTally>> GetAnswerTalliesAsync(Guid pollId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(b => b.PollId == pollId)
            .SelectMany(b => b.Answers)
            .GroupBy(a => new { a.QuestionId, a.CandidateMemberId })
            .Select(g => new PollAnswerTally(
                g.Key.QuestionId,
                g.Key.CandidateMemberId,
                g.Count(),
                g.Sum(a => a.Score ?? 0)))
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
