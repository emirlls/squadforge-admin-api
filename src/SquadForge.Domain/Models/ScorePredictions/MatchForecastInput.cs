using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Models.ScorePredictions;

/// <summary>One past result from a team's point of view.</summary>
public record GoalRecord(int GoalsFor, int GoalsAgainst);

/// <param name="RecentResults">The team's latest results, most recent first.</param>
/// <param name="SquadRating">Average overall rating (1-10) of the players expected to start; null when unknown.</param>
public record TeamForm(IReadOnlyList<GoalRecord> RecentResults, decimal? SquadRating);

/// <param name="HeadToHead">Earlier meetings of the two teams from the home team's point of view, most recent first.</param>
public record MatchForecastInput(
    MatchFormat Format,
    TeamForm Home,
    TeamForm Away,
    IReadOnlyList<GoalRecord> HeadToHead
);
