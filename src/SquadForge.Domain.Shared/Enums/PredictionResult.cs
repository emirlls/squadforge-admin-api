namespace SquadForge.Enums;

/// <summary>How close a score prediction came once the match result is official.</summary>
public enum PredictionResult
{
    Missed = 1,
    CorrectOutcome = 2,
    ExactScore = 3
}
