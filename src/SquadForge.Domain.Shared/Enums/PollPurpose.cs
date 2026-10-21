namespace SquadForge.Enums;

public enum PollPurpose
{
    /// <summary>Teammates rate selected players' skills; results update the players' skill ratings.</summary>
    SkillAssessment = 1,

    /// <summary>Post-match survey (man of the match, fastest player, ...); results feed match statistics.</summary>
    MatchReview = 2
}
