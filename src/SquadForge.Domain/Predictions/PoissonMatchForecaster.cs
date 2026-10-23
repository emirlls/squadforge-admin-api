using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Models.ScorePredictions;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Predictions;

/// <summary>
/// Treats each side's goals as a Poisson process. A side's expected goals come from how much it scores and how much
/// its opponent concedes, recent results weighing more, then nudged by squad ratings and earlier meetings of the two
/// teams. With little history the numbers lean on a typical score for the format, so a forecast is available from
/// the very first match.
/// </summary>
[ExposeServices(typeof(IMatchForecaster), IncludeSelf = true)]
public class PoissonMatchForecaster : IMatchForecaster, ITransientDependency
{
    /// <summary>Goals one side scores in a typical game; small pitches see far more goals than full-size football.</summary>
    private const double TypicalSmallSidedGoals = 4.5;
    private const double TypicalElevenASideGoals = 1.4;

    /// <summary>How many matches' worth of weight the typical score carries against real results.</summary>
    private const double PriorWeight = 3.0;

    /// <summary>Each older result counts this much of the one after it.</summary>
    private const double RecencyDecay = 0.85;

    /// <summary>How strongly a gap in squad ratings shifts the expected goals.</summary>
    private const double RatingInfluence = 1.0;

    /// <summary>When neither side's chance of winning is this much higher than the other's, a draw is predicted.</summary>
    private const double CloseCallMargin = 0.05;

    private const double MaxHeadToHeadWeight = 0.5;
    private const double MinExpectedGoals = 0.2;
    private const int ProbabilityDecimals = 3;
    private const int ExpectedGoalsDecimals = 1;

    public ScoreForecast Forecast(MatchForecastInput input)
    {
        var baseline = GetBaseline(input);

        var homeAttack = WeightedAverage(input.Home.RecentResults, r => r.GoalsFor, baseline);
        var homeDefence = WeightedAverage(input.Home.RecentResults, r => r.GoalsAgainst, baseline);
        var awayAttack = WeightedAverage(input.Away.RecentResults, r => r.GoalsFor, baseline);
        var awayDefence = WeightedAverage(input.Away.RecentResults, r => r.GoalsAgainst, baseline);

        var strength = GetStrengthFactor(input.Home.SquadRating, input.Away.SquadRating);
        var expectedHome = homeAttack * awayDefence / baseline * strength;
        var expectedAway = awayAttack * homeDefence / baseline / strength;

        (expectedHome, expectedAway) = BlendWithHeadToHead(expectedHome, expectedAway, input.HeadToHead);

        return BuildForecast(
            input,
            Math.Clamp(expectedHome, MinExpectedGoals, MatchConstants.MaxScore),
            Math.Clamp(expectedAway, MinExpectedGoals, MatchConstants.MaxScore));
    }

    /// <summary>Goals of one side in one game across both teams' results, leaning on the typical score.</summary>
    private static double GetBaseline(MatchForecastInput input)
    {
        var typicalGoals = input.Format == MatchFormat.ElevenASide ? TypicalElevenASideGoals : TypicalSmallSidedGoals;
        var goals = input.Home.RecentResults
            .Concat(input.Away.RecentResults)
            .SelectMany(r => new[] { r.GoalsFor, r.GoalsAgainst })
            .ToList();

        return (goals.Sum() + PriorWeight * typicalGoals) / (goals.Count + PriorWeight);
    }

    private static double WeightedAverage(IReadOnlyList<GoalRecord> results, Func<GoalRecord, int> goals, double prior)
    {
        var sum = PriorWeight * prior;
        var totalWeight = PriorWeight;
        var weight = 1.0;

        foreach (var result in results)
        {
            sum += weight * goals(result);
            totalWeight += weight;
            weight *= RecencyDecay;
        }

        return sum / totalWeight;
    }

    private static double GetStrengthFactor(decimal? homeRating, decimal? awayRating)
    {
        if (homeRating is not > 0 || awayRating is not > 0)
        {
            return 1;
        }

        return Math.Pow((double)(homeRating.Value / awayRating.Value), RatingInfluence / 2);
    }

    private static (double Home, double Away) BlendWithHeadToHead(double home, double away, IReadOnlyList<GoalRecord> meetings)
    {
        if (meetings.Count == 0)
        {
            return (home, away);
        }

        var weight = Math.Min(MaxHeadToHeadWeight, meetings.Count / (meetings.Count + PriorWeight));
        return (
            (1 - weight) * home + weight * meetings.Average(m => m.GoalsFor),
            (1 - weight) * away + weight * meetings.Average(m => m.GoalsAgainst));
    }

    private static ScoreForecast BuildForecast(MatchForecastInput input, double expectedHome, double expectedAway)
    {
        var maxGoals = GetMaxGoals(Math.Max(expectedHome, expectedAway));
        var home = GetPoissonDistribution(expectedHome, maxGoals);
        var away = GetPoissonDistribution(expectedAway, maxGoals);

        double homeWin = 0, draw = 0, awayWin = 0;
        for (var h = 0; h <= maxGoals; h++)
        {
            for (var a = 0; a <= maxGoals; a++)
            {
                var probability = home[h] * away[a];
                if (h > a)
                {
                    homeWin += probability;
                }
                else if (h == a)
                {
                    draw += probability;
                }
                else
                {
                    awayWin += probability;
                }
            }
        }

        var (homeScore, awayScore) = GetMostLikelyScore(home, away, GetMostLikelyOutcome(homeWin, draw, awayWin));

        return new ScoreForecast(
            homeScore,
            awayScore,
            Round(expectedHome, ExpectedGoalsDecimals),
            Round(expectedAway, ExpectedGoalsDecimals),
            Round(homeWin, ProbabilityDecimals),
            Round(draw, ProbabilityDecimals),
            Round(awayWin, ProbabilityDecimals),
            input.Home.RecentResults.Count,
            input.Away.RecentResults.Count,
            input.HeadToHead.Count
        );
    }

    /// <summary>Far enough into the tail that the cut-off probability is negligible.</summary>
    private static int GetMaxGoals(double expectedGoals)
    {
        return Math.Min(MatchConstants.MaxScore, (int)Math.Ceiling(expectedGoals + 6 * Math.Sqrt(expectedGoals)) + 1);
    }

    private static double[] GetPoissonDistribution(double mean, int maxGoals)
    {
        var probabilities = new double[maxGoals + 1];
        probabilities[0] = Math.Exp(-mean);
        for (var goals = 1; goals <= maxGoals; goals++)
        {
            probabilities[goals] = probabilities[goals - 1] * mean / goals;
        }

        var total = probabilities.Sum();
        return probabilities.Select(p => p / total).ToArray();
    }

    /// <returns>1 for a home win, 0 for a draw, -1 for an away win.</returns>
    private static int GetMostLikelyOutcome(double homeWin, double draw, double awayWin)
    {
        if (Math.Abs(homeWin - awayWin) < CloseCallMargin || (draw > homeWin && draw > awayWin))
        {
            return 0;
        }

        return homeWin > awayWin ? 1 : -1;
    }

    /// <summary>The single most likely score that agrees with the predicted outcome, so the two never contradict.</summary>
    private static (int Home, int Away) GetMostLikelyScore(double[] home, double[] away, int outcome)
    {
        var best = (Home: 0, Away: 0);
        var bestProbability = -1.0;

        for (var h = 0; h < home.Length; h++)
        {
            for (var a = 0; a < away.Length; a++)
            {
                var probability = home[h] * away[a];
                if (Math.Sign(h - a) == outcome && probability > bestProbability)
                {
                    best = (h, a);
                    bestProbability = probability;
                }
            }
        }

        return best;
    }

    private static decimal Round(double value, int decimals) => Math.Round((decimal)value, decimals);
}
