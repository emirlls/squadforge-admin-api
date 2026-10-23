using System.Linq;
using Shouldly;
using SquadForge.Enums;
using SquadForge.Models.ScorePredictions;
using Xunit;

namespace SquadForge.Predictions;

public class PoissonMatchForecasterTests
{
    private readonly PoissonMatchForecaster _forecaster = new();

    private static TeamForm NoHistory(decimal? rating = null) => new([], rating);

    private static TeamForm Results(params (int For, int Against)[] results)
    {
        return new TeamForm(results.Select(r => new GoalRecord(r.For, r.Against)).ToList(), null);
    }

    private static void ShouldBeAProbabilityDistribution(ScoreForecast forecast)
    {
        (forecast.HomeWinProbability + forecast.DrawProbability + forecast.AwayWinProbability).ShouldBeInRange(0.997m, 1.003m);
    }

    [Fact]
    public void Two_unknown_teams_are_too_close_to_call()
    {
        var forecast = _forecaster.Forecast(new MatchForecastInput(MatchFormat.SevenASide, NoHistory(), NoHistory(), []));

        forecast.HomeWinProbability.ShouldBe(forecast.AwayWinProbability);
        forecast.HomeScore.ShouldBe(forecast.AwayScore);
        forecast.ExpectedHomeGoals.ShouldBeGreaterThan(2m);
        forecast.HomeMatchesConsidered.ShouldBe(0);
        ShouldBeAProbabilityDistribution(forecast);
    }

    [Fact]
    public void A_team_that_scores_a_lot_and_concedes_little_is_the_favourite()
    {
        var strong = Results((7, 2), (6, 3), (8, 1), (5, 2));
        var weak = Results((2, 6), (1, 7), (3, 5), (2, 8));

        var forecast = _forecaster.Forecast(new MatchForecastInput(MatchFormat.SevenASide, weak, strong, []));

        forecast.AwayWinProbability.ShouldBeGreaterThan(0.6m);
        forecast.AwayScore.ShouldBeGreaterThan(forecast.HomeScore);
        forecast.ExpectedAwayGoals.ShouldBeGreaterThan(forecast.ExpectedHomeGoals);
        forecast.HomeMatchesConsidered.ShouldBe(4);
        forecast.AwayMatchesConsidered.ShouldBe(4);
        ShouldBeAProbabilityDistribution(forecast);
    }

    [Fact]
    public void A_better_rated_squad_tips_an_otherwise_even_match()
    {
        var forecast = _forecaster.Forecast(new MatchForecastInput(MatchFormat.FiveASide, NoHistory(7.5m), NoHistory(5m), []));

        forecast.HomeWinProbability.ShouldBeGreaterThan(forecast.AwayWinProbability);
        forecast.HomeScore.ShouldBeGreaterThan(forecast.AwayScore);
    }

    [Fact]
    public void Earlier_meetings_of_the_two_teams_count()
    {
        var even = Results((4, 4), (5, 5), (3, 3));
        GoalRecord[] homeAlwaysWon = [new(6, 2), new(5, 1), new(7, 3)];

        var withoutHistory = _forecaster.Forecast(new MatchForecastInput(MatchFormat.SevenASide, even, even, []));
        var withHistory = _forecaster.Forecast(new MatchForecastInput(MatchFormat.SevenASide, even, even, homeAlwaysWon));

        withHistory.HomeWinProbability.ShouldBeGreaterThan(withoutHistory.HomeWinProbability);
        withHistory.HeadToHeadMatchesConsidered.ShouldBe(3);
    }

    [Fact]
    public void Full_size_football_expects_far_fewer_goals()
    {
        var smallSided = _forecaster.Forecast(new MatchForecastInput(MatchFormat.SevenASide, NoHistory(), NoHistory(), []));
        var elevenASide = _forecaster.Forecast(new MatchForecastInput(MatchFormat.ElevenASide, NoHistory(), NoHistory(), []));

        elevenASide.ExpectedHomeGoals.ShouldBeLessThan(smallSided.ExpectedHomeGoals);
        elevenASide.DrawProbability.ShouldBeGreaterThan(smallSided.DrawProbability);
    }
}
