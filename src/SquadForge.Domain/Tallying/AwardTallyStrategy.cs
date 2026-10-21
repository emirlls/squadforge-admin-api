using System.Collections.Generic;
using System.Linq;
using SquadForge.Entities.Polls;
using SquadForge.Enums;
using SquadForge.Models.Polls;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Tallying;

/// <summary>Most votes wins; a tie at the top produces co-winners (e.g. two men of the match).</summary>
[ExposeServices(typeof(IPollQuestionTallyStrategy), IncludeSelf = true)]
public class AwardTallyStrategy : IPollQuestionTallyStrategy, ITransientDependency
{
    public bool CanTally(PollQuestionType questionType) => questionType == PollQuestionType.Award;

    public IReadOnlyList<PollQuestionOutcome> Tally(PollQuestion question, IReadOnlyCollection<PollAnswerTally> tallies)
    {
        return RankedOutcomeBuilder.Build(
            question.Id,
            tallies.Where(t => t.QuestionId == question.Id),
            rankingScore: t => t.VoteCount,
            averageScore: _ => null
        );
    }
}
