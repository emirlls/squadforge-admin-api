namespace SquadForge.Dtos.ScorePredictions;

/// <summary>The predicted score as home - away.</summary>
public record ScorePredictionSubmitDto(int HomeScore, int AwayScore);
