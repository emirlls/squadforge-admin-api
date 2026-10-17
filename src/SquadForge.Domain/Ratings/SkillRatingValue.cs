namespace SquadForge.Ratings;

/// <summary>An averaged skill score (1-10) together with how many votes produced it.</summary>
public readonly record struct SkillRatingValue(decimal Value, int VoteCount);
