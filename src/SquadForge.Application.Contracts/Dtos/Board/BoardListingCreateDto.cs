using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.Board;

/// <param name="Location">District or pitch, e.g. "Kadıköy, Yıldız Halı Saha".</param>
/// <param name="StartsAt">When the game is; the listing closes then. Without it the listing runs for 14 days.</param>
/// <param name="WantedLine">The part of the pitch a player is needed for, if any.</param>
public record BoardListingCreateDto(
    string Title,
    string? Description,
    string? Location,
    DateTime? StartsAt,
    int PlayersNeeded,
    PositionLine? WantedLine
);
