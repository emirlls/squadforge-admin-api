using System;
using SquadForge.Enums;

namespace SquadForge.Models.Board;

/// <param name="Location">Free text such as a district or a pitch ("Kadıköy, Yıldız Halı Saha").</param>
/// <param name="StartsAt">When the game is; the listing closes then. Without it the listing runs for a fixed period.</param>
/// <param name="WantedLine">The part of the pitch the team needs a player for, if any.</param>
public record BoardListingModel(
    string Title,
    string? Description,
    string? Location,
    DateTime? StartsAt,
    int PlayersNeeded,
    PositionLine? WantedLine
);
