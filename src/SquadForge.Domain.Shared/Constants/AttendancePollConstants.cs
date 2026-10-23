namespace SquadForge.Constants;

public static class AttendancePollConstants
{
    public const int TitleMaxLength = 128;
    public const int DescriptionMaxLength = 512;

    /// <summary>How far ahead a game can be planned.</summary>
    public const int MaxDaysAhead = 60;

    /// <summary>Polls whose game has not started yet and that are not cancelled.</summary>
    public const int MaxUpcomingPerTeam = 10;
}
