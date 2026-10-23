using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.Board;

/// <summary>The current user's own application to a listing, as they filled it in.</summary>
public record OwnBoardApplicationDto(
    Guid Id,
    int? Age,
    PlayerPosition? Position,
    string? Message,
    string? ContactPhone,
    bool SharesPlayerCard,
    BoardApplicationStatus Status,
    DateTime CreationTime,
    DateTime? DecidedAt
);
