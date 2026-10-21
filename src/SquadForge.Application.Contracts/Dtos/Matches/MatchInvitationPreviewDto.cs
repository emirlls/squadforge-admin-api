using System;
using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Dtos.Matches;

/// <param name="EligibleTeams">Teams the current user coaches that can take the challenge.</param>
public record MatchInvitationPreviewDto(
    Guid MatchId,
    MatchTeamDto HomeTeam,
    string HomeCoachName,
    MatchFormat Format,
    DateTime? KickoffAt,
    int DurationMinutes,
    MatchVenueDto? Venue,
    string? Notes,
    DateTime ExpiresAt,
    bool IsUsable,
    IReadOnlyList<MatchTeamDto> EligibleTeams
);
