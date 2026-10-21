using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Models.Polls;

namespace SquadForge.Tallying;

/// <summary>Dense-ranks candidates by a score; everyone sharing the top score is a winner.</summary>
internal static class RankedOutcomeBuilder
{
    public static IReadOnlyList<PollQuestionOutcome> Build(
        Guid questionId,
        IEnumerable<PollAnswerTally> tallies,
        Func<PollAnswerTally, decimal> rankingScore,
        Func<PollAnswerTally, decimal?> averageScore
    )
    {
        var ordered = tallies
            .Where(t => t.VoteCount > 0)
            .Select(t => (Tally: t, Score: rankingScore(t)))
            .OrderByDescending(t => t.Score)
            .ThenByDescending(t => t.Tally.VoteCount)
            .ToList();

        var outcomes = new List<PollQuestionOutcome>(ordered.Count);
        var rank = 0;
        decimal? previousScore = null;

        foreach (var (tally, score) in ordered)
        {
            if (score != previousScore)
            {
                rank++;
                previousScore = score;
            }

            outcomes.Add(new PollQuestionOutcome(
                questionId,
                tally.CandidateMemberId,
                tally.VoteCount,
                averageScore(tally),
                rank,
                IsWinner: rank == 1
            ));
        }

        return outcomes;
    }
}
