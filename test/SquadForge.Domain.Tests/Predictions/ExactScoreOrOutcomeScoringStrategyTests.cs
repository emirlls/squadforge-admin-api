using Shouldly;
using SquadForge.Constants;
using SquadForge.Enums;
using Xunit;

namespace SquadForge.Predictions;

public class ExactScoreOrOutcomeScoringStrategyTests
{
    private readonly ExactScoreOrOutcomeScoringStrategy _strategy = new();

    [Theory]
    [InlineData(3, 1, 3, 1, PredictionResult.ExactScore, ScorePredictionConstants.ExactScorePoints)]
    [InlineData(2, 1, 6, 2, PredictionResult.CorrectOutcome, ScorePredictionConstants.CorrectOutcomePoints)]
    [InlineData(2, 2, 4, 4, PredictionResult.CorrectOutcome, ScorePredictionConstants.CorrectOutcomePoints)]
    [InlineData(0, 3, 1, 5, PredictionResult.CorrectOutcome, ScorePredictionConstants.CorrectOutcomePoints)]
    [InlineData(3, 1, 1, 3, PredictionResult.Missed, 0)]
    [InlineData(2, 2, 3, 2, PredictionResult.Missed, 0)]
    public void Exact_scores_earn_the_most_and_the_right_winner_still_counts(
        int predictedHome, int predictedAway, int actualHome, int actualAway, PredictionResult result, int points)
    {
        var score = _strategy.Score(predictedHome, predictedAway, actualHome, actualAway);

        score.Result.ShouldBe(result);
        score.Points.ShouldBe(points);
    }
}
