using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.Lineups;

/// <param name="PositionCode">Short code such as GK, CB, ST.</param>
/// <param name="X">0 (left touchline) - 100 (right touchline).</param>
/// <param name="Y">0 (own goal line) - 100 (opponent goal line).</param>
/// <param name="Rating">The assigned player's rating at this slot's position.</param>
public record LineupSlotDto(
    int SlotIndex,
    PlayerPosition Position,
    string PositionCode,
    double X,
    double Y,
    Guid? TeamMemberId,
    string? DisplayName,
    int? ShirtNumber,
    decimal? Rating
);
