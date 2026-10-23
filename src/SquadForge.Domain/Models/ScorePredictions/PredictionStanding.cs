using System;

namespace SquadForge.Models.ScorePredictions;

/// <summary>A member's totals over their settled predictions.</summary>
public record PredictionStanding(
    Guid TeamMemberId,
    int Predictions,
    int Points,
    int ExactScores,
    int CorrectOutcomes
);
