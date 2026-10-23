using System;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Models.ScorePredictions;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Predictions;

/// <summary>The exact score earns the most; otherwise picking the right winner (or a draw) still earns a point.</summary>
[ExposeServices(typeof(IPredictionScoringStrategy), IncludeSelf = true)]
public class ExactScoreOrOutcomeScoringStrategy : IPredictionScoringStrategy, ITransientDependency
{
    public PredictionScore Score(int predictedHome, int predictedAway, int actualHome, int actualAway)
    {
        if (predictedHome == actualHome && predictedAway == actualAway)
        {
            return new PredictionScore(PredictionResult.ExactScore, ScorePredictionConstants.ExactScorePoints);
        }

        return Math.Sign(predictedHome - predictedAway) == Math.Sign(actualHome - actualAway)
            ? new PredictionScore(PredictionResult.CorrectOutcome, ScorePredictionConstants.CorrectOutcomePoints)
            : new PredictionScore(PredictionResult.Missed, 0);
    }
}
