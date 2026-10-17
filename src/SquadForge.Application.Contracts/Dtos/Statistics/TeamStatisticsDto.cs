using System;
using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Dtos.Statistics;

/// <param name="Form">Outcomes of the last five completed matches, most recent first.</param>
/// <param name="SquadStrength">Average overall rating of the squad (1-10).</param>
public record TeamStatisticsDto(
    Guid TeamId,
    string TeamName,
    TeamRecordDto Record,
    IReadOnlyList<MatchOutcome> Form,
    decimal SquadStrength,
    IReadOnlyList<PlayerStatisticsDto> Players,
    IReadOnlyList<AwardLeaderDto> AwardLeaders,
    DateTime GeneratedAt
);

/// <param name="Points">Three for a win, one for a draw.</param>
/// <param name="WinRate">Percentage of matches won (0-100).</param>
public record TeamRecordDto(
    int Played,
    int Wins,
    int Draws,
    int Losses,
    int GoalsFor,
    int GoalsAgainst,
    int GoalDifference,
    int CleanSheets,
    int Points,
    decimal WinRate
);

/// <param name="Appearances">Completed matches the player was on the team sheet for.</param>
/// <param name="Awards">Post-match awards won (co-winners included).</param>
/// <param name="AverageMatchRating">Average of the teammates' post-match performance ratings.</param>
public record PlayerStatisticsDto(
    Guid TeamMemberId,
    string DisplayName,
    int? ShirtNumber,
    PlayerPosition? PrimaryPosition,
    decimal OverallRating,
    int Appearances,
    int Starts,
    int Awards,
    int ManOfTheMatchAwards,
    decimal? AverageMatchRating,
    int RatedMatches
);

/// <summary>Who won a given award the most often, e.g. "most often voted the fastest player".</summary>
public record AwardLeaderDto(
    MatchAwardType AwardType,
    string Title,
    Guid TeamMemberId,
    string DisplayName,
    int Count
);
