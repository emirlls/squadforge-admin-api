using SquadForge.Models.ScorePredictions;

namespace SquadForge.Predictions;

/// <summary>Predicts a match score from what is known about both teams.</summary>
public interface IMatchForecaster
{
    ScoreForecast Forecast(MatchForecastInput input);
}
