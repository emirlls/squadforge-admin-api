using System;
using System.Linq;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Entities.AttendancePolls;
using SquadForge.Entities.Teams;
using SquadForge.Etos.AttendancePolls;
using Xunit;

namespace SquadForge.AttendancePolls;

public class AttendancePollTests
{
    private static readonly DateTime KickoffAt = TestData.Now.AddDays(2);

    private static AttendancePoll Open(Team team, params Guid[] inviteeMemberIds)
    {
        return new AttendancePoll(Guid.NewGuid(), team.Id, null, "Perşembe maçı", null, KickoffAt, inviteeMemberIds);
    }

    private static int UpdatedEventCount(AttendancePoll poll)
    {
        return poll.GetDistributedEvents().Count(e => e.EventData is AttendancePollUpdatedEto);
    }

    [Fact]
    public void A_whole_team_poll_asks_every_member_including_players_who_join_later()
    {
        var team = TestData.CreateTeam(players: 2);
        var poll = Open(team);

        var newcomer = team.AddMember(Guid.NewGuid(), Guid.NewGuid(), "Yeni oyuncu", TestData.Now, TestData.MaxSquadSize);

        poll.IsForWholeTeam.ShouldBeTrue();
        poll.IsInvited(newcomer.Id).ShouldBeTrue();
        poll.GetAudience(team).Count.ShouldBe(3 + 1);
        poll.GetDistributedEvents().ShouldHaveSingleItem().EventData.ShouldBeOfType<AttendancePollOpenedEto>();
    }

    [Fact]
    public void A_poll_for_selected_players_asks_only_them()
    {
        var team = TestData.CreateTeam(players: 3);
        var selected = team.Players().Take(2).Select(m => m.Id).ToArray();
        var poll = Open(team, selected);

        poll.IsForWholeTeam.ShouldBeFalse();
        poll.GetAudience(team).Select(m => m.Id).ShouldBe(selected, ignoreOrder: true);
        poll.IsInvited(team.Coach().Id).ShouldBeFalse();
        Should.NotThrow(() => poll.EnsureIsInvited(selected[0]));
        new Action(() => poll.EnsureIsInvited(team.Coach().Id)).ShouldFailWith(ExceptionCodes.AttendancePoll.NotInvited);
    }

    [Fact]
    public void Answers_are_accepted_until_the_game_starts()
    {
        var poll = Open(TestData.CreateTeam(players: 1));

        poll.AcceptsResponsesAt(KickoffAt.AddMinutes(-1)).ShouldBeTrue();
        poll.AcceptsResponsesAt(KickoffAt).ShouldBeFalse();
        new Action(() => poll.EnsureAcceptsResponsesAt(KickoffAt))
            .ShouldFailWith(ExceptionCodes.AttendancePoll.ResponsesClosed);
    }

    [Fact]
    public void A_cancelled_poll_takes_no_more_answers()
    {
        var poll = Open(TestData.CreateTeam(players: 1));

        poll.Cancel(TestData.Now);

        poll.IsCancelled.ShouldBeTrue();
        poll.AcceptsResponsesAt(TestData.Now).ShouldBeFalse();
        UpdatedEventCount(poll).ShouldBe(1);
        new Action(() => poll.Cancel(TestData.Now)).ShouldFailWith(ExceptionCodes.AttendancePoll.ResponsesClosed);
    }

    [Fact]
    public void A_game_that_has_started_cannot_be_cancelled()
    {
        var poll = Open(TestData.CreateTeam(players: 1));

        new Action(() => poll.Cancel(KickoffAt.AddMinutes(5))).ShouldFailWith(ExceptionCodes.AttendancePoll.ResponsesClosed);
    }

    [Fact]
    public void Adding_invitees_skips_players_already_asked()
    {
        var team = TestData.CreateTeam(players: 3);
        var players = team.Players();
        var poll = Open(team, players[0].Id);

        var added = poll.AddInvitees([players[0].Id, players[1].Id, players[1].Id], TestData.Now);

        added.ShouldBe([players[1].Id]);
        poll.Invitees.Select(i => i.TeamMemberId).ShouldBe([players[0].Id, players[1].Id], ignoreOrder: true);
        UpdatedEventCount(poll).ShouldBe(1);
    }

    [Fact]
    public void Adding_invitees_to_a_whole_team_poll_changes_nothing()
    {
        var team = TestData.CreateTeam(players: 2);
        var poll = Open(team);

        var added = poll.AddInvitees([team.Players()[0].Id], TestData.Now);

        added.ShouldBeEmpty();
        poll.Invitees.ShouldBeEmpty();
        UpdatedEventCount(poll).ShouldBe(0);
    }

    [Fact]
    public void A_match_poll_follows_a_new_kickoff_time_unless_cancelled()
    {
        var poll = Open(TestData.CreateTeam(players: 1));
        var later = KickoffAt.AddHours(3);

        poll.Reschedule(later);
        poll.Reschedule(later);

        poll.StartsAt.ShouldBe(later);
        UpdatedEventCount(poll).ShouldBe(1);

        poll.Cancel(TestData.Now);
        poll.Reschedule(later.AddDays(1));

        poll.StartsAt.ShouldBe(later);
    }
}
