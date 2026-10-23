namespace SquadForge.Constants;

/// <summary>
/// Stable distributed event names (RabbitMQ routing keys). Never rename a published event.
/// </summary>
public static class EventConstants
{
    private const string Prefix = "SquadForge.";

    public const string TeamUpdated = $"{Prefix}Team.Updated";
    public const string TeamMemberJoined = $"{Prefix}Team.MemberJoined";
    public const string TeamMemberLeft = $"{Prefix}Team.MemberLeft";
    public const string LineupChanged = $"{Prefix}Lineup.Changed";
    public const string PollOpened = $"{Prefix}Poll.Opened";
    public const string PollBallotSubmitted = $"{Prefix}Poll.BallotSubmitted";
    public const string PollCandidatesAdded = $"{Prefix}Poll.CandidatesAdded";
    public const string PollClosed = $"{Prefix}Poll.Closed";
    public const string MatchScheduled = $"{Prefix}Match.Scheduled";
    public const string MatchUpdated = $"{Prefix}Match.Updated";
    public const string MatchResultProposed = $"{Prefix}Match.ResultProposed";
    public const string MatchCompleted = $"{Prefix}Match.Completed";
    public const string MatchCancelled = $"{Prefix}Match.Cancelled";
    public const string AttendancePollOpened = $"{Prefix}AttendancePoll.Opened";
    public const string AttendancePollUpdated = $"{Prefix}AttendancePoll.Updated";
    public const string AttendanceResponded = $"{Prefix}AttendancePoll.Responded";
    public const string ScorePredictionSubmitted = $"{Prefix}ScorePrediction.Submitted";
    public const string ScorePredictionsSettled = $"{Prefix}ScorePrediction.Settled";
    public const string BoardApplicationSubmitted = $"{Prefix}Board.ApplicationSubmitted";
    public const string BoardApplicationDecided = $"{Prefix}Board.ApplicationDecided";
}
