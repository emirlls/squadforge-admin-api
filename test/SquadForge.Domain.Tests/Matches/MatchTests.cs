using System;
using System.Linq;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Entities.Matches;
using SquadForge.Enums;
using SquadForge.Etos.Matches;
using Xunit;

namespace SquadForge.Matches;

public class MatchTests
{
    private static readonly Guid Home = Guid.NewGuid();
    private static readonly Guid Away = Guid.NewGuid();

    private static Match CreateScheduledMatch(DateTime? kickoffAt = null)
    {
        var match = new Match(Guid.NewGuid(), Home, MatchFormat.SevenASide, "token", TestData.Now.AddDays(3));
        match.InitializeDetails(kickoffAt, null, new MatchVenue("Yıldız Halı Saha"), null, TestData.Now);
        match.AcceptInvitation(Away, TestData.Now);
        return match;
    }

    [Fact]
    public void Accepting_the_challenge_schedules_the_match()
    {
        var match = CreateScheduledMatch();

        match.Status.ShouldBe(MatchStatus.Scheduled);
        match.AwayTeamId.ShouldBe(Away);
        match.GetDistributedEvents().Select(e => e.EventData).OfType<MatchScheduledEto>().ShouldHaveSingleItem();
    }

    [Fact]
    public void An_expired_challenge_cannot_be_accepted()
    {
        var match = new Match(Guid.NewGuid(), Home, MatchFormat.SevenASide, "token", TestData.Now.AddHours(1));

        Action accept = () => match.AcceptInvitation(Away, TestData.Now.AddHours(2));

        accept.ShouldFailWith(ExceptionCodes.Match.InvitationExpired);
    }

    [Fact]
    public void A_team_cannot_play_itself()
    {
        var match = new Match(Guid.NewGuid(), Home, MatchFormat.SevenASide, "token", TestData.Now.AddHours(1));

        Action accept = () => match.AcceptInvitation(Home, TestData.Now);

        accept.ShouldFailWith(ExceptionCodes.Match.CannotPlayAgainstItself);
    }

    [Fact]
    public void The_score_needs_the_other_coach_to_confirm()
    {
        var match = CreateScheduledMatch();
        match.ProposeResult(Home, 5, 3, TestData.Now);

        match.Status.ShouldBe(MatchStatus.ResultPending);
        Action confirmOwn = () => match.ConfirmResult(Home, TestData.Now);
        confirmOwn.ShouldFailWith(ExceptionCodes.Match.CannotConfirmOwnResult);

        match.ConfirmResult(Away, TestData.Now);

        match.Status.ShouldBe(MatchStatus.Completed);
        (match.HomeScore, match.AwayScore).ShouldBe((5, 3));
        match.GetOutcomeFor(Home).ShouldBe(MatchOutcome.Win);
        match.GetOutcomeFor(Away).ShouldBe(MatchOutcome.Loss);
    }

    [Fact]
    public void Both_coaches_reporting_the_same_score_completes_the_match()
    {
        var match = CreateScheduledMatch();
        match.ProposeResult(Home, 2, 2, TestData.Now);

        match.ProposeResult(Away, 2, 2, TestData.Now);

        match.Status.ShouldBe(MatchStatus.Completed);
        match.GetOutcomeFor(Home).ShouldBe(MatchOutcome.Draw);
    }

    [Fact]
    public void A_different_counter_score_replaces_the_pending_one()
    {
        var match = CreateScheduledMatch();
        match.ProposeResult(Home, 4, 1, TestData.Now);

        match.ProposeResult(Away, 3, 1, TestData.Now);

        match.Status.ShouldBe(MatchStatus.ResultPending);
        match.ResultProposedByTeamId.ShouldBe(Away);
        match.ProposedHomeScore.ShouldBe(3);
    }

    [Fact]
    public void The_result_cannot_be_entered_before_kick_off()
    {
        var match = CreateScheduledMatch(kickoffAt: TestData.Now.AddDays(1));

        Action propose = () => match.ProposeResult(Home, 1, 0, TestData.Now);

        propose.ShouldFailWith(ExceptionCodes.Match.ResultBeforeKickoff);
    }

    [Fact]
    public void Only_the_two_teams_can_touch_the_match()
    {
        var match = CreateScheduledMatch();

        Action cancel = () => match.Cancel(Guid.NewGuid(), "rain", TestData.Now);

        cancel.ShouldFailWith(ExceptionCodes.Match.NotParticipantCoach);
    }

    [Fact]
    public void A_completed_match_cannot_be_cancelled()
    {
        var match = CreateScheduledMatch();
        match.ProposeResult(Home, 1, 0, TestData.Now);
        match.ConfirmResult(Away, TestData.Now);

        Action cancel = () => match.Cancel(Home, null, TestData.Now);

        cancel.ShouldFailWith(ExceptionCodes.Match.InvalidStatus);
    }

    [Fact]
    public void A_reported_result_must_be_answered_not_cancelled_by_the_other_side()
    {
        var match = CreateScheduledMatch();
        match.ProposeResult(Home, 3, 0, TestData.Now);

        Action cancel = () => match.Cancel(Away, null, TestData.Now);

        cancel.ShouldFailWith(ExceptionCodes.Match.ResultAwaitingResponse);
    }

    [Fact]
    public void The_side_that_reported_a_result_can_still_cancel()
    {
        var match = CreateScheduledMatch();
        match.ProposeResult(Home, 3, 0, TestData.Now);

        match.Cancel(Home, "wrong score", TestData.Now);

        match.Status.ShouldBe(MatchStatus.Cancelled);
    }
}
