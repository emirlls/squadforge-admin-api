using System;
using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Dtos.Lineups;

/// <param name="TeamStrength">Average positional rating (1-10) of the starters.</param>
public record LineupDto(
    Guid Id,
    Guid TeamId,
    string Name,
    string FormationCode,
    MatchFormat Format,
    Guid? CaptainMemberId,
    string? Notes,
    bool IsComplete,
    decimal TeamStrength,
    IReadOnlyList<LineupSlotDto> Slots,
    IReadOnlyList<LineupSubstituteDto> Substitutes,
    DateTime? LastModificationTime
);
