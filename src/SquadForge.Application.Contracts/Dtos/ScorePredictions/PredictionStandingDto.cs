using System;

namespace SquadForge.Dtos.ScorePredictions;

/// <param name="Rank">Members with equal points and exact scores share a rank.</param>
public record PredictionStandingDto(
    int Rank,
    Guid TeamMemberId,
    string DisplayName,
    int? ShirtNumber,
    int Points,
    int Predictions,
    int ExactScores,
    int CorrectOutcomes
);
