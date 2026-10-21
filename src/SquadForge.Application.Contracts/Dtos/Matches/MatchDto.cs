using System;
using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Dtos.Matches;

/// <param name="MySide">The side of the team the current user plays for, if any.</param>
/// <param name="CanManage">True when the current user is the head coach of one of the sides.</param>
/// <param name="Invitation">The challenge link; only visible to the home coach while waiting for an opponent.</param>
public record MatchDto(
    Guid Id,
    MatchFormat Format,
    MatchStatus Status,
    MatchTeamDto HomeTeam,
    MatchTeamDto? AwayTeam,
    DateTime? KickoffAt,
    int DurationMinutes,
    MatchVenueDto? Venue,
    string? Notes,
    int? HomeScore,
    int? AwayScore,
    MatchPendingResultDto? PendingResult,
    MatchSide? MySide,
    bool CanManage,
    MatchInvitationDto? Invitation,
    IReadOnlyList<MatchParticipantDto> HomeTeamSheet,
    IReadOnlyList<MatchParticipantDto> AwayTeamSheet,
    DateTime? CompletedAt,
    DateTime? CancelledAt,
    string? CancellationReason,
    DateTime CreationTime
);
