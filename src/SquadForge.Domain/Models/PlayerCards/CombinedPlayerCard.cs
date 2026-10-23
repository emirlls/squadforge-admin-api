using System.Collections.Generic;
using SquadForge.Enums;
using SquadForge.Ratings;

namespace SquadForge.Models.PlayerCards;

/// <param name="Skills">Every attribute; vote counts are summed over the teams, values weighted by them.</param>
/// <param name="BestPosition"><c>null</c> until someone rated the player in any team.</param>
/// <param name="PrimaryPosition">The position the player set in the team where they got the most votes.</param>
public record CombinedPlayerCard(
    IReadOnlyDictionary<SkillAttribute, SkillRatingValue> Skills,
    decimal OverallRating,
    PlayerPosition? BestPosition,
    PlayerPosition? PrimaryPosition
);
