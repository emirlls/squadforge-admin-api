using System;
using System.Collections.Generic;
using SquadForge.Dtos.Matches;
using SquadForge.Enums;

namespace SquadForge.Dtos.ScorePredictions;

/// <param name="Side">Where the team plays, so the screen can show its own score first.</param>
/// <param name="IsOpen">Whether predictions are still accepted; they lock at kick-off.</param>
/// <param name="Predictions">Every teammate's prediction, visible as soon as it is made. Scores are home - away.</param>
public record MatchPredictionsDto(
    MatchSummaryDto Match,
    Guid TeamId,
    MatchSide Side,
    bool IsOpen,
    ScorePredictionDto? MyPrediction,
    IReadOnlyList<ScorePredictionDto> Predictions
);
