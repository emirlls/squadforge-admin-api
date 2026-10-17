using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Entities.Polls;
using SquadForge.Models.Polls;
using Volo.Abp.Domain.Services;

namespace SquadForge.Tallying;

public class PollTallyService : DomainService
{
    private readonly IReadOnlyList<IPollQuestionTallyStrategy> _strategies;

    public PollTallyService(IEnumerable<IPollQuestionTallyStrategy> strategies)
    {
        _strategies = strategies.ToList();
    }

    public IReadOnlyList<PollQuestionOutcome> Tally(Poll poll, IReadOnlyCollection<PollAnswerTally> tallies)
    {
        return poll.Questions
            .SelectMany(question => GetStrategy(question).Tally(question, tallies))
            .ToList();
    }

    private IPollQuestionTallyStrategy GetStrategy(PollQuestion question)
    {
        return _strategies.FirstOrDefault(s => s.CanTally(question.Type))
               ?? throw new InvalidOperationException($"No tally strategy is registered for {question.Type} questions.");
    }
}
