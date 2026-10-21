namespace SquadForge.Enums;

public enum PollQuestionType
{
    /// <summary>Score (1-10) every candidate on one skill attribute.</summary>
    SkillRating = 1,

    /// <summary>Pick a single candidate (e.g. man of the match).</summary>
    Award = 2,

    /// <summary>Score (1-10) every candidate's match performance.</summary>
    PerformanceRating = 3
}
