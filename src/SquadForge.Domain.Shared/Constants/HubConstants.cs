using System;

namespace SquadForge.Constants;

/// <summary>
/// SignalR contract shared with clients: hub route, group names and the client-side method names pushed by the server.
/// </summary>
public static class HubConstants
{
    public const string Route = "/signalr-hubs/squad-forge";
    public const string AccessTokenQueryParameter = "access_token";

    public static class Groups
    {
        public static string Team(Guid teamId) => $"team:{teamId}";
    }

    public static class Methods
    {
        public const string TeamUpdated = nameof(TeamUpdated);
        public const string MemberJoined = nameof(MemberJoined);
        public const string MemberLeft = nameof(MemberLeft);
        public const string LineupChanged = nameof(LineupChanged);
        public const string PollOpened = nameof(PollOpened);
        public const string PollBallotSubmitted = nameof(PollBallotSubmitted);
        public const string PollCandidatesAdded = nameof(PollCandidatesAdded);
        public const string PollClosed = nameof(PollClosed);
        public const string MatchScheduled = nameof(MatchScheduled);
        public const string MatchUpdated = nameof(MatchUpdated);
        public const string MatchResultProposed = nameof(MatchResultProposed);
        public const string MatchCompleted = nameof(MatchCompleted);
        public const string MatchCancelled = nameof(MatchCancelled);
        public const string AttendancePollOpened = nameof(AttendancePollOpened);
        public const string AttendancePollUpdated = nameof(AttendancePollUpdated);
        public const string AttendanceResponded = nameof(AttendanceResponded);
        public const string ScorePredictionSubmitted = nameof(ScorePredictionSubmitted);
        public const string ScorePredictionsSettled = nameof(ScorePredictionsSettled);
        public const string BoardApplicationSubmitted = nameof(BoardApplicationSubmitted);
        public const string BoardApplicationDecided = nameof(BoardApplicationDecided);
    }
}
