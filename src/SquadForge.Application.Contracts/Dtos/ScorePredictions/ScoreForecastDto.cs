namespace SquadForge.Dtos.ScorePredictions;

/// <summary>The computer's prediction. Scores are home - away and probabilities are between 0 and 1.</summary>
/// <param name="HomeMatchesConsidered">How many recent results of the home team the forecast is based on.</param>
public record ScoreForecastDto(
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
