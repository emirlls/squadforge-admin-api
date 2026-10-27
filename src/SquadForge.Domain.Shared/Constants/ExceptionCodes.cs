namespace SquadForge.Constants;

/// <summary>
/// Business exception codes. Each code is also the localization key in <c>Localization/SquadForge/*.json</c>.
/// </summary>
public static class ExceptionCodes
{
    private const string Prefix = "SquadForge:";

    public static class Team
    {
        private const string TeamPrefix = $"{Prefix}Team:";
        public const string NotMember = $"{TeamPrefix}001";
        public const string NotHeadCoach = $"{TeamPrefix}002";
        public const string AlreadyMember = $"{TeamPrefix}003";
        public const string SquadIsFull = $"{TeamPrefix}004";
        public const string MemberNotFound = $"{TeamPrefix}005";
        public const string ShirtNumberTaken = $"{TeamPrefix}006";
        public const string HeadCoachCannotLeave = $"{TeamPrefix}007";
        public const string CannotRemoveHeadCoach = $"{TeamPrefix}008";
        public const string MemberAlreadyHeadCoach = $"{TeamPrefix}009";
        public const string CoachedTeamLimitReached = $"{TeamPrefix}010";
        public const string HasActiveMatches = $"{TeamPrefix}011";
        public const string InvalidColor = $"{TeamPrefix}012";
        public const string InvalidShirtNumber = $"{TeamPrefix}013";
    }

    public static class TeamInvitation
    {
        private const string InvitationPrefix = $"{Prefix}TeamInvitation:";
        public const string NotFound = $"{InvitationPrefix}001";
        public const string Expired = $"{InvitationPrefix}002";
        public const string Revoked = $"{InvitationPrefix}003";
        public const string UsageLimitReached = $"{InvitationPrefix}004";
        public const string InvalidValidity = $"{InvitationPrefix}005";
        public const string InvalidMaxUses = $"{InvitationPrefix}006";
        public const string TooManyUsable = $"{InvitationPrefix}007";
    }

    public static class Lineup
    {
        private const string LineupPrefix = $"{Prefix}Lineup:";
        public const string FormationNotFound = $"{LineupPrefix}001";
        public const string SlotNotFound = $"{LineupPrefix}002";
        public const string MemberNotInTeam = $"{LineupPrefix}003";
        public const string DuplicatePlayer = $"{LineupPrefix}004";
        public const string CaptainMustBeStarter = $"{LineupPrefix}005";
        public const string TooManySubstitutes = $"{LineupPrefix}006";
        public const string FormatMismatch = $"{LineupPrefix}007";
        public const string IncompleteLineup = $"{LineupPrefix}008";
        public const string LimitReached = $"{LineupPrefix}009";
    }

    public static class Poll
    {
        private const string PollPrefix = $"{Prefix}Poll:";
        public const string NotOpen = $"{PollPrefix}001";
        public const string VotingPeriodEnded = $"{PollPrefix}002";
        public const string InvalidDeadline = $"{PollPrefix}003";
        public const string NoCandidates = $"{PollPrefix}004";
        public const string NoQuestions = $"{PollPrefix}005";
        public const string TooManyQuestions = $"{PollPrefix}006";
        public const string CandidateNotInTeam = $"{PollPrefix}007";
        public const string QuestionNotFound = $"{PollPrefix}008";
        public const string CandidateNotInPoll = $"{PollPrefix}009";
        public const string SelfVoteNotAllowed = $"{PollPrefix}010";
        public const string ScoreOutOfRange = $"{PollPrefix}011";
        public const string AwardAllowsSingleChoice = $"{PollPrefix}012";
        public const string ScoreRequired = $"{PollPrefix}013";
        public const string ScoreNotAllowed = $"{PollPrefix}014";
        public const string DuplicateAnswer = $"{PollPrefix}015";
        public const string VoterNotAllowed = $"{PollPrefix}016";
        public const string QuestionTypeNotAllowed = $"{PollPrefix}017";
        public const string DuplicateSkillAttribute = $"{PollPrefix}018";
        public const string MatchNotPlayed = $"{PollPrefix}019";
        public const string EmptyBallot = $"{PollPrefix}020";
        public const string ResultsNotAvailable = $"{PollPrefix}021";
        public const string CustomAwardTitleRequired = $"{PollPrefix}022";
        public const string SkillAttributeRequired = $"{PollPrefix}023";
        public const string NotEnoughCandidates = $"{PollPrefix}024";
        public const string TooManyOpen = $"{PollPrefix}025";
    }

    public static class Match
    {
        private const string MatchPrefix = $"{Prefix}Match:";
        public const string InvitationNotFound = $"{MatchPrefix}001";
        public const string InvitationExpired = $"{MatchPrefix}002";
        public const string CannotPlayAgainstItself = $"{MatchPrefix}003";
        public const string NotParticipantCoach = $"{MatchPrefix}004";
        public const string NotParticipantMember = $"{MatchPrefix}005";
        public const string InvalidStatus = $"{MatchPrefix}006";
        public const string ResultBeforeKickoff = $"{MatchPrefix}007";
        public const string NoPendingResult = $"{MatchPrefix}008";
        public const string CannotConfirmOwnResult = $"{MatchPrefix}009";
        public const string InvalidScore = $"{MatchPrefix}010";
        public const string SameCoachForBothTeams = $"{MatchPrefix}011";
        public const string LineupBelongsToAnotherTeam = $"{MatchPrefix}012";
        public const string InvalidDuration = $"{MatchPrefix}013";
        public const string KickoffInPast = $"{MatchPrefix}014";
        public const string InvalidCoordinates = $"{MatchPrefix}015";
        public const string PlayerInBothTeams = $"{MatchPrefix}016";
        public const string InvalidInvitationValidity = $"{MatchPrefix}017";
        public const string TooManyActive = $"{MatchPrefix}018";
        public const string ResultAwaitingResponse = $"{MatchPrefix}019";
    }

    public static class TeamLogo
    {
        private const string LogoPrefix = $"{Prefix}TeamLogo:";
        public const string Empty = $"{LogoPrefix}001";
        public const string TooLarge = $"{LogoPrefix}002";
        public const string UnsupportedFormat = $"{LogoPrefix}003";
        public const string NotFound = $"{LogoPrefix}004";
    }

    public static class Account
    {
        private const string AccountPrefix = $"{Prefix}Account:";
        public const string InvalidEmailConfirmationLink = $"{AccountPrefix}001";
    }

    public static class Captcha
    {
        private const string CaptchaPrefix = $"{Prefix}Captcha:";
        public const string Failed = $"{CaptchaPrefix}001";
        public const string Unavailable = $"{CaptchaPrefix}002";
    }

    public static class AttendancePoll
    {
        private const string AttendancePrefix = $"{Prefix}AttendancePoll:";
        public const string InvalidStartTime = $"{AttendancePrefix}001";
        public const string InviteeNotInTeam = $"{AttendancePrefix}002";
        public const string NotInvited = $"{AttendancePrefix}003";
        public const string ResponsesClosed = $"{AttendancePrefix}004";
        public const string MatchNotUpcoming = $"{AttendancePrefix}005";
        public const string TooManyUpcoming = $"{AttendancePrefix}006";
    }

    public static class ScorePrediction
    {
        private const string PredictionPrefix = $"{Prefix}ScorePrediction:";
        public const string NotOpenYet = $"{PredictionPrefix}001";
        public const string Closed = $"{PredictionPrefix}002";
    }

    public static class ProfilePhoto
    {
        private const string PhotoPrefix = $"{Prefix}ProfilePhoto:";
        public const string Disabled = $"{PhotoPrefix}001";
        public const string Empty = $"{PhotoPrefix}002";
        public const string TooLarge = $"{PhotoPrefix}003";
        public const string UnsupportedFormat = $"{PhotoPrefix}004";
        public const string NotFound = $"{PhotoPrefix}005";
    }

    public static class City
    {
        private const string CityPrefix = $"{Prefix}City:";
        public const string Unknown = $"{CityPrefix}001";
    }

    public static class Board
    {
        private const string BoardPrefix = $"{Prefix}Board:";
        public const string TeamCityRequired = $"{BoardPrefix}001";
        public const string ListingClosed = $"{BoardPrefix}002";
        public const string OwnTeamListing = $"{BoardPrefix}003";
        public const string InvalidStartTime = $"{BoardPrefix}004";
        public const string TooManyOpen = $"{BoardPrefix}005";
        public const string FeedNotEnabled = $"{BoardPrefix}006";
        public const string CityRequired = $"{BoardPrefix}007";
        public const string ApplicationDecided = $"{BoardPrefix}008";
    }
}
