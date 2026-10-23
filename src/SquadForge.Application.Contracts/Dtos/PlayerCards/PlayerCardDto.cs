using System.Collections.Generic;
using SquadForge.Dtos.Teams;
using SquadForge.Enums;

namespace SquadForge.Dtos.PlayerCards;

/// <summary>
/// A player's overall card across all their teams: each team's voted skills weigh by their number of votes.
/// </summary>
/// <param name="PhotoUrl"><c>null</c> without a photo or while profile photos are switched off.</param>
/// <param name="BestPosition">The position the voted skills suit best; <c>null</c> until someone rated the player.</param>
/// <param name="Teams">Where the ratings come from; empty when the card is shown to someone else.</param>
public record PlayerCardDto(
    string DisplayName,
    string? PhotoUrl,
    decimal OverallRating,
    PlayerPosition? BestPosition,
    PlayerPosition? PrimaryPosition,
    IReadOnlyList<SkillRatingDto> SkillRatings,
    IReadOnlyList<PlayerCardTeamDto> Teams
);
