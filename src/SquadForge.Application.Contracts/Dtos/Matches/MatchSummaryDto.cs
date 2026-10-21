using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.Matches;

public record MatchSummaryDto(
    Guid Id,
    MatchFormat Format,
    MatchStatus Status,
    MatchTeamDto HomeTeam,
    MatchTeamDto? AwayTeam,
    DateTime? KickoffAt,
    string? VenueName,
    int? HomeScore,
    int? AwayScore,
    DateTime CreationTime
);
