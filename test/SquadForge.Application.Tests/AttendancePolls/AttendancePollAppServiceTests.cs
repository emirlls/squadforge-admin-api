using System;
using System.Linq;
using System.Threading.Tasks;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Dtos.AttendancePolls;
using SquadForge.Dtos.Matches;
using SquadForge.Dtos.Teams;
using SquadForge.Enums;
using SquadForge.Security;
using Volo.Abp;
using Xunit;

namespace SquadForge.AttendancePolls;

public class AttendancePollAppServiceTests : SquadForgeApplicationTestBase
{
    private static AttendancePollCreateDto ThursdayGame(params Guid[] inviteeMemberIds)
    {
        return new AttendancePollCreateDto("Perşembe maçı", "Saat 21:00, Yıldız Halı Saha", null, DateTime.UtcNow.AddDays(2), inviteeMemberIds);
    }

    private static TeamMemberDto Member(TeamDto team, TestUser user) => team.Members.Single(m => m.UserId == user.Id);

    private Task<AttendancePollDto> RespondAsync(TestUser user, Guid pollId, AttendanceAnswer answer)
    {
        return AsUserAsync(user, () => AttendancePollAppService.RespondAsync(pollId, new AttendanceRespondDto(answer)));
    }

    [Fact]
    public async Task The_whole_team_answers_and_everyone_sees_who_comes()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1, TestUsers.PlayerA2);
        var poll = await AsUserAsync(TestUsers.CoachA, () => AttendancePollAppService.CreateAsync(team.Id, ThursdayGame()));

        await RespondAsync(TestUsers.PlayerA1, poll.Id, AttendanceAnswer.Yes);
        await RespondAsync(TestUsers.PlayerA2, poll.Id, AttendanceAnswer.Maybe);
        var changed = await RespondAsync(TestUsers.PlayerA2, poll.Id, AttendanceAnswer.No);
        var seenByKerem = await AsUserAsync(TestUsers.PlayerA1, () => AttendancePollAppService.GetAsync(poll.Id));

        changed.MyAnswer.ShouldBe(AttendanceAnswer.No);
        seenByKerem.MyAnswer.ShouldBe(AttendanceAnswer.Yes);
        seenByKerem.CanRespond.ShouldBeTrue();
        seenByKerem.Counts.ShouldBe(new AttendanceCountsDto(Yes: 1, No: 1, Maybe: 0, NoAnswer: 1));
        seenByKerem.Members.Single(m => m.TeamMemberId == Member(team, TestUsers.PlayerA2).Id).Answer.ShouldBe(AttendanceAnswer.No);
        seenByKerem.Members.Single(m => m.TeamMemberId == Member(team, TestUsers.CoachA).Id).Answer.ShouldBeNull();
    }

    [Fact]
    public async Task A_player_who_joins_later_is_asked_in_a_whole_team_poll()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1);
        var poll = await AsUserAsync(TestUsers.CoachA, () => AttendancePollAppService.CreateAsync(team.Id, ThursdayGame()));
        var newcomer = NewPlayers("yeni", 1).Single();
        await JoinTeamAsync(TestUsers.CoachA, team.Id, newcomer);

        var answered = await RespondAsync(newcomer, poll.Id, AttendanceAnswer.Yes);

        answered.Members.Count.ShouldBe(3);
        answered.Counts.Yes.ShouldBe(1);
    }

    [Fact]
    public async Task Players_left_out_answer_only_after_the_coach_adds_them()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1, TestUsers.PlayerA2);
        var poll = await AsUserAsync(TestUsers.CoachA, () =>
            AttendancePollAppService.CreateAsync(team.Id, ThursdayGame(Member(team, TestUsers.PlayerA1).Id)));

        var leftOut = await Should.ThrowAsync<BusinessException>(RespondAsync(TestUsers.PlayerA2, poll.Id, AttendanceAnswer.Yes));
        var seenByUgurcan = await AsUserAsync(TestUsers.PlayerA2, () => AttendancePollAppService.GetAsync(poll.Id));
        await AsUserAsync(TestUsers.CoachA, () => AttendancePollAppService.AddInviteesAsync(poll.Id,
            new AttendanceInviteesAddDto([Member(team, TestUsers.PlayerA2).Id])));
        var answered = await RespondAsync(TestUsers.PlayerA2, poll.Id, AttendanceAnswer.Maybe);

        leftOut.Code.ShouldBe(ExceptionCodes.AttendancePoll.NotInvited);
        seenByUgurcan.CanRespond.ShouldBeFalse();
        seenByUgurcan.Members.ShouldHaveSingleItem();
        answered.Members.Count.ShouldBe(2);
        answered.MyAnswer.ShouldBe(AttendanceAnswer.Maybe);
    }

    [Fact]
    public async Task A_match_poll_starts_at_kickoff_and_follows_the_match()
    {
        var teamA = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1);
        var teamB = await CreateTeamAsync(TestUsers.CoachB, "Güney Kartalları", TestUsers.PlayerB1);
        var match = await ScheduleMatchAsync(teamA, teamB, DateTime.UtcNow.AddDays(3));

        var poll = await AsUserAsync(TestUsers.CoachA, () => AttendancePollAppService.CreateAsync(teamA.Id,
            new AttendancePollCreateDto("Kartallar maçı", null, match.Id, StartsAt: null, InviteeMemberIds: null)));
        var moved = await AsUserAsync(TestUsers.CoachB, () => MatchAppService.UpdateDetailsAsync(match.Id,
            new MatchDetailsUpdateDto(match.KickoffAt!.Value.AddHours(2), null, null, null)));
        var afterMove = await AsUserAsync(TestUsers.PlayerA1, () => AttendancePollAppService.GetAsync(poll.Id));
        await AsUserAsync(TestUsers.CoachB, () => MatchAppService.CancelAsync(match.Id, new MatchCancelDto("Saha kapalı")));
        var afterCancel = await AsUserAsync(TestUsers.PlayerA1, () => AttendancePollAppService.GetAsync(poll.Id));

        poll.MatchId.ShouldBe(match.Id);
        poll.StartsAt.ShouldBe(match.KickoffAt!.Value);
        afterMove.StartsAt.ShouldBe(moved.KickoffAt!.Value);
        afterCancel.IsCancelled.ShouldBeTrue();
        afterCancel.CanRespond.ShouldBeFalse();
    }

    [Fact]
    public async Task A_cancelled_poll_takes_no_answers_and_leaves_the_upcoming_list()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1);
        var poll = await AsUserAsync(TestUsers.CoachA, () => AttendancePollAppService.CreateAsync(team.Id, ThursdayGame()));

        await AsUserAsync(TestUsers.CoachA, () => AttendancePollAppService.CancelAsync(poll.Id));
        var exception = await Should.ThrowAsync<BusinessException>(RespondAsync(TestUsers.PlayerA1, poll.Id, AttendanceAnswer.Yes));
        var upcoming = await AsUserAsync(TestUsers.PlayerA1, () =>
            AttendancePollAppService.GetListAsync(team.Id, new AttendancePollListInput { Upcoming = true }));
        var past = await AsUserAsync(TestUsers.PlayerA1, () =>
            AttendancePollAppService.GetListAsync(team.Id, new AttendancePollListInput { Upcoming = false }));

        exception.Code.ShouldBe(ExceptionCodes.AttendancePoll.ResponsesClosed);
        upcoming.TotalCount.ShouldBe(0);
        past.Items.ShouldHaveSingleItem().IsCancelled.ShouldBeTrue();
    }

    [Fact]
    public async Task Players_cannot_open_attendance_polls()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1);

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.PlayerA1, () =>
            AttendancePollAppService.CreateAsync(team.Id, ThursdayGame())));

        exception.Code.ShouldBe(ExceptionCodes.Team.NotHeadCoach);
    }

    [Fact]
    public async Task Other_teams_cannot_see_the_poll()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1);
        var poll = await AsUserAsync(TestUsers.CoachA, () => AttendancePollAppService.CreateAsync(team.Id, ThursdayGame()));

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.CoachB, () =>
            AttendancePollAppService.GetAsync(poll.Id)));

        exception.Code.ShouldBe(ExceptionCodes.Team.NotMember);
    }

    [Fact]
    public async Task A_poll_needs_a_start_time_in_the_near_future()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1);

        var past = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.CoachA, () =>
            AttendancePollAppService.CreateAsync(team.Id, ThursdayGame() with { StartsAt = DateTime.UtcNow.AddHours(-1) })));
        var tooFar = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.CoachA, () =>
            AttendancePollAppService.CreateAsync(team.Id, ThursdayGame() with
            {
                StartsAt = DateTime.UtcNow.AddDays(AttendancePollConstants.MaxDaysAhead + 1)
            })));

        past.Code.ShouldBe(ExceptionCodes.AttendancePoll.InvalidStartTime);
        tooFar.Code.ShouldBe(ExceptionCodes.AttendancePoll.InvalidStartTime);
    }
}
