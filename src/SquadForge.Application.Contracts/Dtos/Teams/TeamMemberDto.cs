using System;
using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Dtos.Teams;

/// <param name="OverallRating">Rating (1-10) at the primary position, or at the best-fitting one.</param>
/// <param name="BestPosition">The position the voted skills suit best; <c>null</c> until someone rated the player.</param>
/// <param name="PhotoUrl">The user's profile photo; <c>null</c> without a photo or while profile photos are switched off.</param>
public record TeamMemberDto(
    Guid Id,
    Guid UserId,
    string DisplayName,
    TeamRole Role,
    int? ShirtNumber,
    PlayerPosition? PrimaryPosition,
    PlayerPosition? SecondaryPosition,
    PreferredFoot? PreferredFoot,
    DateTime JoinedAt,
    decimal OverallRating,
    PlayerPosition? BestPosition,
    IReadOnlyList<SkillRatingDto> SkillRatings,
    string? PhotoUrl
);
