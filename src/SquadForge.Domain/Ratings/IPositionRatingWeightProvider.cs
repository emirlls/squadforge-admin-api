using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Ratings;

/// <summary>
/// How much each skill attribute matters for a position. The weights of a position add up to 1.
/// </summary>
public interface IPositionRatingWeightProvider
{
    IReadOnlyDictionary<SkillAttribute, decimal> GetWeights(PlayerPosition position);
}
