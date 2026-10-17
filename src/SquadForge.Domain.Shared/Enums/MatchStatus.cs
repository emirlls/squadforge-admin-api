namespace SquadForge.Enums;

public enum MatchStatus
{
    /// <summary>Created by the home coach; the challenge link has not been accepted yet.</summary>
    AwaitingOpponent = 1,

    Scheduled = 2,

    /// <summary>One coach reported a score; waiting for the other coach to confirm it.</summary>
    ResultPending = 3,

    Completed = 4,
    Cancelled = 5
}
