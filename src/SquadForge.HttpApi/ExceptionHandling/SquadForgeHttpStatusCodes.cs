using System.Collections.Generic;
using System.Linq;
using System.Net;
using SquadForge.Constants;
using Volo.Abp.Reflection;

namespace SquadForge.ExceptionHandling;

/// <summary>
/// HTTP status of every business error code. ABP answers unmapped business exceptions with 403, which would
/// hide validation-like errors, so every code defaults to 400 unless it is listed here.
/// </summary>
public static class SquadForgeHttpStatusCodes
{
    private static readonly IReadOnlyDictionary<string, HttpStatusCode> Overrides = new Dictionary<string, HttpStatusCode>
    {
        // The caller is not allowed to act on the resource.
        [ExceptionCodes.Team.NotMember] = HttpStatusCode.Forbidden,
        [ExceptionCodes.Team.NotHeadCoach] = HttpStatusCode.Forbidden,
        [ExceptionCodes.Match.NotParticipantCoach] = HttpStatusCode.Forbidden,
        [ExceptionCodes.Match.NotParticipantMember] = HttpStatusCode.Forbidden,
        [ExceptionCodes.Poll.VoterNotAllowed] = HttpStatusCode.Forbidden,
        [ExceptionCodes.AttendancePoll.NotInvited] = HttpStatusCode.Forbidden,

        // Unknown links or files.
        [ExceptionCodes.TeamInvitation.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.Match.InvitationNotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.Team.MemberNotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.TeamLogo.NotFound] = HttpStatusCode.NotFound,
        [ExceptionCodes.ProfilePhoto.NotFound] = HttpStatusCode.NotFound,

        // Links that existed but can no longer be used.
        [ExceptionCodes.TeamInvitation.Expired] = HttpStatusCode.Gone,
        [ExceptionCodes.TeamInvitation.Revoked] = HttpStatusCode.Gone,
        [ExceptionCodes.TeamInvitation.UsageLimitReached] = HttpStatusCode.Gone,
        [ExceptionCodes.Match.InvitationExpired] = HttpStatusCode.Gone,
        [ExceptionCodes.Account.InvalidEmailConfirmationLink] = HttpStatusCode.Gone,

        // Valid request that conflicts with the current state.
        [ExceptionCodes.Team.AlreadyMember] = HttpStatusCode.Conflict,
        [ExceptionCodes.Team.SquadIsFull] = HttpStatusCode.Conflict,
        [ExceptionCodes.Team.ShirtNumberTaken] = HttpStatusCode.Conflict,
        [ExceptionCodes.Team.HeadCoachCannotLeave] = HttpStatusCode.Conflict,
        [ExceptionCodes.Team.CannotRemoveHeadCoach] = HttpStatusCode.Conflict,
        [ExceptionCodes.Team.MemberAlreadyHeadCoach] = HttpStatusCode.Conflict,
        [ExceptionCodes.Team.CoachedTeamLimitReached] = HttpStatusCode.Conflict,
        [ExceptionCodes.Team.HasActiveMatches] = HttpStatusCode.Conflict,
        [ExceptionCodes.Poll.NotOpen] = HttpStatusCode.Conflict,
        [ExceptionCodes.Poll.VotingPeriodEnded] = HttpStatusCode.Conflict,
        [ExceptionCodes.Poll.ResultsNotAvailable] = HttpStatusCode.Conflict,
        [ExceptionCodes.Poll.MatchNotPlayed] = HttpStatusCode.Conflict,
        [ExceptionCodes.Match.InvalidStatus] = HttpStatusCode.Conflict,
        [ExceptionCodes.Match.ResultBeforeKickoff] = HttpStatusCode.Conflict,
        [ExceptionCodes.Match.NoPendingResult] = HttpStatusCode.Conflict,
        [ExceptionCodes.Match.CannotConfirmOwnResult] = HttpStatusCode.Conflict,
        [ExceptionCodes.Match.CannotPlayAgainstItself] = HttpStatusCode.Conflict,
        [ExceptionCodes.Match.SameCoachForBothTeams] = HttpStatusCode.Conflict,
        [ExceptionCodes.Match.PlayerInBothTeams] = HttpStatusCode.Conflict,
        [ExceptionCodes.Match.ResultAwaitingResponse] = HttpStatusCode.Conflict,
        [ExceptionCodes.AttendancePoll.ResponsesClosed] = HttpStatusCode.Conflict,
        [ExceptionCodes.AttendancePoll.MatchNotUpcoming] = HttpStatusCode.Conflict,
        [ExceptionCodes.ScorePrediction.NotOpenYet] = HttpStatusCode.Conflict,
        [ExceptionCodes.ScorePrediction.Closed] = HttpStatusCode.Conflict,
        [ExceptionCodes.ProfilePhoto.Disabled] = HttpStatusCode.Conflict,
        [ExceptionCodes.Board.TeamCityRequired] = HttpStatusCode.Conflict,
        [ExceptionCodes.Board.ListingClosed] = HttpStatusCode.Conflict,
        [ExceptionCodes.Board.OwnTeamListing] = HttpStatusCode.Conflict,
        [ExceptionCodes.Board.FeedNotEnabled] = HttpStatusCode.Conflict,
        [ExceptionCodes.Board.ApplicationDecided] = HttpStatusCode.Conflict,

        // Per-team caps on how much a team can hold at once.
        [ExceptionCodes.TeamInvitation.TooManyUsable] = HttpStatusCode.Conflict,
        [ExceptionCodes.Lineup.LimitReached] = HttpStatusCode.Conflict,
        [ExceptionCodes.Poll.TooManyOpen] = HttpStatusCode.Conflict,
        [ExceptionCodes.Match.TooManyActive] = HttpStatusCode.Conflict,
        [ExceptionCodes.AttendancePoll.TooManyUpcoming] = HttpStatusCode.Conflict,
        [ExceptionCodes.Board.TooManyOpen] = HttpStatusCode.Conflict,

        // The bot check could not be done right now; the visitor may simply retry.
        [ExceptionCodes.Captcha.Unavailable] = HttpStatusCode.ServiceUnavailable,

        [ExceptionCodes.TeamLogo.TooLarge] = HttpStatusCode.RequestEntityTooLarge,
        [ExceptionCodes.ProfilePhoto.TooLarge] = HttpStatusCode.RequestEntityTooLarge
    };

    public static IEnumerable<(string Code, HttpStatusCode StatusCode)> GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(ExceptionCodes))
            .Select(code => (code, Overrides.GetValueOrDefault(code, HttpStatusCode.BadRequest)));
    }
}
