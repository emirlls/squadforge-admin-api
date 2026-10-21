using System.Collections.Generic;
using SquadForge.Entities.Teams;
using SquadForge.Enums;

namespace SquadForge.Ratings;

public interface IPlayerRatingCalculator
{
    /// <summary>Weighted rating (1-10) of a skill profile when playing the given position.</summary>
    decimal CalculateForPosition(IReadOnlyDictionary<SkillAttribute, decimal> skills, PlayerPosition position);

    /// <summary>The member's rating at the primary position, or at the best-fitting position when none is set.</summary>
    decimal CalculateOverall(TeamMember member);

    PlayerPosition GetBestPosition(IReadOnlyDictionary<SkillAttribute, decimal> skills);
}
