using System;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Entities.Matches;
using SquadForge.Entities.ScorePredictions;
using SquadForge.Enums;
using SquadForge.Managers.ScorePredictions;
using SquadForge.Models.ScorePredictions;
using Xunit;

namespace SquadForge.ScorePredictions;

public class ScorePredictionTests
{
    private static readonly Guid Home = Guid.NewGuid();
    private static readonly Guid Away = Guid.NewGuid();

    private static Match CreateMatch(DateTime? kickoffAt, bool accepted = true)
    {
        var match = new Match(Guid.NewGuid(), Home, MatchFormat.SevenASide, "token", TestData.Now.AddDays(3));
        match.InitializeDetails(kickoffAt, null, null, null, TestData.Now);
        if (accepted)
        {
            match.AcceptInvitation(Away, TestData.Now);
        }

        return match;
    }

    private static ScorePrediction Predict(int home, int away)
    {
        return new ScorePrediction(Guid.NewGuid(), Guid.NewGuid(), Home, Guid.NewGuid(), Guid.NewGuid(), home, away);
    }

    [Fact]
    public void Predictions_lock_at_kickoff()
    {
        var kickoffAt = TestData.Now.AddHours(2);
        var match = CreateMatch(kickoffAt);

        ScorePredictionManager.IsOpenAt(match, kickoffAt.AddMinutes(-1)).ShouldBeTrue();
        ScorePredictionManager.IsOpenAt(match, kickoffAt).ShouldBeFalse();
    }

    [Fact]
    public void Predictions_open_only_once_the_opponent_is_known()
    {
        ScorePredictionManager.IsOpenAt(CreateMatch(null, accepted: false), TestData.Now).ShouldBeFalse();
        ScorePredictionManager.IsOpenAt(CreateMatch(null), TestData.Now.AddDays(30)).ShouldBeTrue();
    }

    [Fact]
    public void A_reported_score_closes_predictions_of_a_match_without_kickoff_time()
    {
        var match = CreateMatch(null);

        match.ProposeResult(Home, 4, 2, TestData.Now);

        ScorePredictionManager.IsOpenAt(match, TestData.Now).ShouldBeFalse();
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, MatchConstants.MaxScore + 1)]
    public void A_score_must_be_realistic(int home, int away)
    {
        new Action(() => Predict(home, away)).ShouldFailWith(ExceptionCodes.Match.InvalidScore);
    }

    [Fact]
    public void A_prediction_keeps_the_latest_score_and_its_points()
    {
        var prediction = Predict(2, 1);

        prediction.ChangeScore(3, 3);
        prediction.Settle(new PredictionScore(PredictionResult.ExactScore, ScorePredictionConstants.ExactScorePoints));

        prediction.HomeScore.ShouldBe(3);
        prediction.AwayScore.ShouldBe(3);
        prediction.IsSettled.ShouldBeTrue();
        prediction.Points.ShouldBe(ScorePredictionConstants.ExactScorePoints);
    }
}
