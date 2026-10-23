namespace SquadForge.Constants;

public static class DatabaseConstants
{
    public const string SchemaName = "squad_forge";
    public const string MigrationHistoryTable = "__EFMigrationsHistory";

    public static class Tables
    {
        public const string Teams = "teams";
        public const string TeamMembers = "team_members";
        public const string MemberSkillRatings = "member_skill_ratings";
        public const string TeamInvitations = "team_invitations";
        public const string Lineups = "lineups";
        public const string LineupSlots = "lineup_slots";
        public const string LineupSubstitutes = "lineup_substitutes";
        public const string Polls = "polls";
        public const string PollQuestions = "poll_questions";
        public const string PollCandidates = "poll_candidates";
        public const string PollQuestionResults = "poll_question_results";
        public const string PollBallots = "poll_ballots";
        public const string PollAnswers = "poll_answers";
        public const string Matches = "matches";
        public const string MatchParticipants = "match_participants";
        public const string AttendancePolls = "attendance_polls";
        public const string AttendanceInvitees = "attendance_invitees";
        public const string AttendanceResponses = "attendance_responses";
        public const string ScorePredictions = "score_predictions";
        public const string ProfilePhotos = "profile_photos";
        public const string PlayerProfiles = "player_profiles";
        public const string BoardListings = "board_listings";
        public const string BoardApplications = "board_applications";
    }
}
