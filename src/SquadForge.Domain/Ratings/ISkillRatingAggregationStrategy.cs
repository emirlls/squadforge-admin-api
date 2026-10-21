namespace SquadForge.Ratings;

/// <summary>
/// Decides how a closed poll's result is merged into a player's existing skill rating.
/// </summary>
public interface ISkillRatingAggregationStrategy
{
    SkillRatingValue Aggregate(SkillRatingValue? current, SkillRatingValue pollResult);
}
