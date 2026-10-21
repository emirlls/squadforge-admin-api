using System;
using System.Collections.Generic;
using SquadForge.Dtos.Matches;
using SquadForge.Enums;

namespace SquadForge.Dtos.Statistics;

/// <param name="HeadToHead">Previous completed meetings of the two teams, this match included.</param>
public record MatchStatisticsDto(
    Guid MatchId,
    MatchStatus Status,
    int? HomeScore,
    int? AwayScore,
    TeamMatchStatisticsDto Home,
    TeamMatchStatisticsDto? Away,
    HeadToHeadDto? HeadToHead
);

/// <param name="TeamStrength">Average positional rating of the starters on the team sheet (1-10).</param>
/// <param name="AverageTeamRating">Average post-match performance rating of the side.</param>
public record TeamMatchStatisticsDto(
    MatchTeamDto Team,
    MatchOutcome? Outcome,
    decimal? TeamStrength,
    IReadOnlyList<MatchParticipantDto> TeamSheet,
    IReadOnlyList<MatchAwardResultDto> Awards,
    IReadOnlyList<PlayerMatchRatingDto> PlayerRatings,
    decimal? AverageTeamRating
);

public record MatchAwardResultDto(
    Guid PollId,
    Guid QuestionId,
    MatchAwardType AwardType,
    string Title,
    int TotalVotes,
    IReadOnlyList<AwardWinnerDto> Winners
);

public record AwardWinnerDto(Guid TeamMemberId, string DisplayName, int VoteCount);

public record PlayerMatchRatingDto(Guid TeamMemberId, string DisplayName, decimal AverageScore, int VoteCount);

public record HeadToHeadDto(int Played, int HomeTeamWins, int AwayTeamWins, int Draws);
