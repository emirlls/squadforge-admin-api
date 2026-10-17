using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Entities.Polls;
using SquadForge.Enums;
using SquadForge.Models.Polls;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Tallying;

/// <summary>Skill and performance ratings: candidates are ranked by their average score.</summary>
[ExposeServices(typeof(IPollQuestionTallyStrategy), IncludeSelf = true)]
public class ScoreTallyStrategy : IPollQuestionTallyStrategy, ITransientDependency
{
    private const int Decimals = 2;

    public bool CanTally(PollQuestionType questionType)
    {
        return questionType is PollQuestionType.SkillRating or PollQuestionType.PerformanceRating;
    }

    public IReadOnlyList<PollQuestionOutcome> Tally(PollQuestion question, IReadOnlyCollection<PollAnswerTally> tallies)
    {
        return RankedOutcomeBuilder.Build(
            question.Id,
            tallies.Where(t => t.QuestionId == question.Id),
            rankingScore: Average,
            averageScore: t => Average(t)
        );
    }

    private static decimal Average(PollAnswerTally tally)
    {
        return Math.Round((decimal)tally.ScoreSum / tally.VoteCount, Decimals);
    }
}
