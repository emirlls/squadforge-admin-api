using System;
using SquadForge.Dtos.PlayerCards;
using SquadForge.Enums;

namespace SquadForge.Dtos.Board;

/// <summary>An application as the listing's head coach sees it.</summary>
/// <param name="PhotoUrl">The applicant's profile photo while profile photos are switched on.</param>
/// <param name="PlayerCard">The applicant's overall card, when they chose to share it.</param>
public record BoardApplicationDto(
    Guid Id,
    Guid ListingId,
    Guid ApplicantUserId,
    string DisplayName,
    string? PhotoUrl,
    int? Age,
    PlayerPosition? Position,
    string? Message,
    string? ContactPhone,
    BoardApplicationStatus Status,
    DateTime CreationTime,
    DateTime? DecidedAt,
    PlayerCardDto? PlayerCard
);
