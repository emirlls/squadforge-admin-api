using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.ScorePredictions;

/// <param name="Result">Null until the match result is official.</param>
public record ScorePredictionDto(
    Guid TeamMemberId,
    string DisplayName,
    int? ShirtNumber,
    int HomeScore,
    int AwayScore,
    PredictionResult? Result,
    int? Points,
    DateTime PredictedAt
);
