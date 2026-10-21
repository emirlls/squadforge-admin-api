using System;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Ratings;

/// <summary>
/// Every vote ever cast weighs the same, so one noisy poll cannot swing an established rating,
/// while a player with few votes still moves quickly towards what teammates think.
/// </summary>
[ExposeServices(typeof(ISkillRatingAggregationStrategy), IncludeSelf = true)]
public class CumulativeAverageSkillRatingStrategy : ISkillRatingAggregationStrategy, ITransientDependency
{
    private const int Decimals = 2;

    public SkillRatingValue Aggregate(SkillRatingValue? current, SkillRatingValue pollResult)
    {
        if (current is null || current.Value.VoteCount == 0)
        {
            return pollResult with { Value = Math.Round(pollResult.Value, Decimals) };
        }

        var totalVotes = current.Value.VoteCount + pollResult.VoteCount;
        var weightedSum = current.Value.Value * current.Value.VoteCount + pollResult.Value * pollResult.VoteCount;

        return new SkillRatingValue(Math.Round(weightedSum / totalVotes, Decimals), totalVotes);
    }
}
