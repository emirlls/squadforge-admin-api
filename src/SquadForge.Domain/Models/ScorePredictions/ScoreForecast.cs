namespace SquadForge.Models.ScorePredictions;

/// <summary>
/// The computer's prediction: the most likely score of the most likely outcome, with the chances of each outcome
/// and how much history it was based on.
/// </summary>
public record ScoreForecast(
    int HomeScore,
    int AwayScore,
    decimal ExpectedHomeGoals,
    decimal ExpectedAwayGoals,
    decimal HomeWinProbability,
    decimal DrawProbability,
    decimal AwayWinProbability,
    int HomeMatchesConsidered,
    int AwayMatchesConsidered,
    int HeadToHeadMatchesConsidered
);
