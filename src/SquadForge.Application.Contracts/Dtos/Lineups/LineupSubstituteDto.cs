using System;

namespace SquadForge.Dtos.Lineups;

public record LineupSubstituteDto(
    int Order,
    Guid TeamMemberId,
    string DisplayName,
    int? ShirtNumber,
    decimal OverallRating
);
