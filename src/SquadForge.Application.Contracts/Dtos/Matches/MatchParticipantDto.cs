using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.Matches;

/// <param name="Position"><c>null</c> for substitutes.</param>
public record MatchParticipantDto(
    Guid TeamMemberId,
    string DisplayName,
    int? ShirtNumber,
    PlayerPosition? Position,
    bool IsStarter,
    bool IsCaptain
);
