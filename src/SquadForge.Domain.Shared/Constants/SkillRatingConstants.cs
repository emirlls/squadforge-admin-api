namespace SquadForge.Constants;

public static class SkillRatingConstants
{
    public const int MinScore = 1;
    public const int MaxScore = 10;

    /// <summary>Rating assumed for an attribute nobody has voted on yet.</summary>
    public const decimal NeutralRating = 5m;

    public const int DefaultMinimumVotes = 2;

    public const int ValuePrecision = 4;
    public const int ValueScale = 2;
}
