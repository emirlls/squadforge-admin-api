namespace SquadForge.Settings;

public static class SquadForgeSettings
{
    private const string Prefix = "SquadForge";

    public const string MaxSquadSize = Prefix + ".Team.MaxSquadSize";
    public const string MaxCoachedTeamsPerUser = Prefix + ".Team.MaxCoachedTeamsPerUser";
    public const string TeamInvitationDefaultValidityHours = Prefix + ".TeamInvitation.DefaultValidityHours";
    public const string MatchInvitationValidityHours = Prefix + ".Match.InvitationValidityHours";
    public const string PollMaxDurationHours = Prefix + ".Poll.MaxDurationHours";
    public const string SkillRatingMinimumVotes = Prefix + ".SkillRating.MinimumVotes";
}
