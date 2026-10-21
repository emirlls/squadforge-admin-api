using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.Lineups;

public record LineupSummaryDto(
    Guid Id,
    string Name,
    string FormationCode,
    MatchFormat Format,
    bool IsComplete,
    DateTime CreationTime,
    DateTime? LastModificationTime
);
