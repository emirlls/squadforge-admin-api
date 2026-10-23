using SquadForge.Models.ScorePredictions;

namespace SquadForge.Predictions;

/// <summary>Decides how many points a score prediction earns against the official result.</summary>
public interface IPredictionScoringStrategy
{
    PredictionScore Score(int predictedHome, int predictedAway, int actualHome, int actualAway);
}
