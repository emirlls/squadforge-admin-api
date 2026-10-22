using System;
using System.Linq;
using System.Threading.Tasks;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Dtos.Polls;
using SquadForge.Dtos.Teams;
using SquadForge.Enums;
using SquadForge.Security;
using Volo.Abp;
using Xunit;

namespace SquadForge.Polls;

public class PollAppServiceTests : SquadForgeApplicationTestBase
{
    private async Task<(TeamDto Team, TeamMemberDto Kerem, TeamMemberDto Ugurcan, PollDto Poll)> OpenPaceAndFinishingPollAsync()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1, TestUsers.PlayerA2);
        var kerem = team.Members.Single(m => m.UserId == TestUsers.PlayerA1.Id);
        var ugurcan = team.Members.Single(m => m.UserId == TestUsers.PlayerA2.Id);

        var poll = await AsUserAsync(TestUsers.CoachA, () => PollAppService.CreateSkillAssessmentAsync(team.Id,
            new SkillAssessmentPollCreateDto(
                "Sezon başı değerlendirme",
                null,
                DateTime.UtcNow.AddHours(1),
                [kerem.Id, ugurcan.Id],
                [SkillAttribute.Pace, SkillAttribute.Finishing])));

        return (team, kerem, ugurcan, poll);
    }

    private static Guid Question(PollDto poll, SkillAttribute attribute)
    {
        return poll.Questions.Single(q => q.SkillAttribute == attribute).Id;
    }

    [Fact]
    public async Task Teammates_votes_become_skill_ratings_when_the_poll_closes()
    {
        var (team, kerem, ugurcan, poll) = await OpenPaceAndFinishingPollAsync();
        var pace = Question(poll, SkillAttribute.Pace);

        await AsUserAsync(TestUsers.CoachA, () => PollAppService.SubmitBallotAsync(poll.Id, new PollBallotSubmitDto(
            [new PollAnswerDto(pace, kerem.Id, 9), new PollAnswerDto(pace, ugurcan.Id, 5)])));
        await AsUserAsync(TestUsers.PlayerA2, () => PollAppService.SubmitBallotAsync(poll.Id, new PollBallotSubmitDto(
            [new PollAnswerDto(pace, kerem.Id, 8)])));
        await AsUserAsync(TestUsers.PlayerA1, () => PollAppService.SubmitBallotAsync(poll.Id, new PollBallotSubmitDto(
            [new PollAnswerDto(pace, ugurcan.Id, 6)])));

        var results = await AsUserAsync(TestUsers.CoachA, () => PollAppService.CloseAsync(poll.Id));
        var paceResults = results.Questions.Single(q => q.QuestionId == pace).Candidates;
        var updatedTeam = await AsUserAsync(TestUsers.CoachA, () => TeamAppService.GetAsync(team.Id));
        var keremAfter = updatedTeam.Members.Single(m => m.Id == kerem.Id);

        results.BallotCount.ShouldBe(3);
        paceResults.Single(c => c.IsWinner).TeamMemberId.ShouldBe(kerem.Id);
        paceResults.Single(c => c.TeamMemberId == kerem.Id).AverageScore.ShouldBe(8.5m);
        keremAfter.SkillRatings.Single(r => r.Attribute == SkillAttribute.Pace).ShouldBe(new SkillRatingDto(SkillAttribute.Pace, 8.5m, 2));
        keremAfter.SkillRatings.Single(r => r.Attribute == SkillAttribute.Finishing).VoteCount.ShouldBe(0);
        keremAfter.BestPosition.ShouldNotBeNull();
    }

    [Fact]
    public async Task A_voter_can_change_their_ballot_and_only_sees_their_own()
    {
        var (_, _, ugurcan, poll) = await OpenPaceAndFinishingPollAsync();
        var pace = Question(poll, SkillAttribute.Pace);

        await AsUserAsync(TestUsers.PlayerA1, () => PollAppService.SubmitBallotAsync(poll.Id, new PollBallotSubmitDto(
            [new PollAnswerDto(pace, ugurcan.Id, 3)])));
        var changed = await AsUserAsync(TestUsers.PlayerA1, () => PollAppService.SubmitBallotAsync(poll.Id, new PollBallotSubmitDto(
            [new PollAnswerDto(pace, ugurcan.Id, 7)])));
        var coachView = await AsUserAsync(TestUsers.CoachA, () => PollAppService.GetAsync(poll.Id));

        changed.MyAnswers.ShouldHaveSingleItem().Score.ShouldBe(7);
        changed.BallotCount.ShouldBe(1);
        coachView.MyAnswers.ShouldBeEmpty();
        coachView.CanVote.ShouldBeTrue();
    }

    [Fact]
    public async Task Results_stay_hidden_while_voting_is_open()
    {
        var (_, _, _, poll) = await OpenPaceAndFinishingPollAsync();

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.PlayerA1, () =>
            PollAppService.GetResultsAsync(poll.Id)));

        exception.Code.ShouldBe(ExceptionCodes.Poll.ResultsNotAvailable);
    }

    [Fact]
    public async Task Players_cannot_open_polls()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1, TestUsers.PlayerA2);

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.PlayerA1, () =>
            PollAppService.CreateSkillAssessmentAsync(team.Id, new SkillAssessmentPollCreateDto(
                "Ben de açayım", null, DateTime.UtcNow.AddHours(1), [team.Members.First().Id], null))));

        exception.Code.ShouldBe(ExceptionCodes.Team.NotHeadCoach);
    }

    [Fact]
    public async Task A_player_who_joins_while_the_poll_is_open_can_be_added_and_rated()
    {
        var (team, _, _, poll) = await OpenPaceAndFinishingPollAsync();
        var newcomerUser = NewPlayers("yeni", 1).Single();
        var newcomer = (await JoinTeamAsync(TestUsers.CoachA, team.Id, newcomerUser)).Members.Single(m => m.UserId == newcomerUser.Id);
        var pace = Question(poll, SkillAttribute.Pace);

        var updated = await AsUserAsync(TestUsers.CoachA, () =>
            PollAppService.AddCandidatesAsync(poll.Id, new PollCandidatesAddDto([newcomer.Id])));
        await AsUserAsync(TestUsers.PlayerA1, () => PollAppService.SubmitBallotAsync(poll.Id, new PollBallotSubmitDto(
            [new PollAnswerDto(pace, newcomer.Id, 7)])));
        var results = await AsUserAsync(TestUsers.CoachA, () => PollAppService.CloseAsync(poll.Id));

        updated.Candidates.Select(c => c.TeamMemberId).ShouldContain(newcomer.Id);
        results.Questions.Single(q => q.QuestionId == pace).Candidates
            .Single(c => c.TeamMemberId == newcomer.Id).AverageScore.ShouldBe(7m);
    }

    [Fact]
    public async Task Only_the_head_coach_adds_candidates()
    {
        var (_, kerem, _, poll) = await OpenPaceAndFinishingPollAsync();

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.PlayerA1, () =>
            PollAppService.AddCandidatesAsync(poll.Id, new PollCandidatesAddDto([kerem.Id]))));

        exception.Code.ShouldBe(ExceptionCodes.Team.NotHeadCoach);
    }

    [Fact]
    public async Task Members_of_another_team_cannot_be_added()
    {
        var (_, _, _, poll) = await OpenPaceAndFinishingPollAsync();
        var rivals = await CreateTeamAsync(TestUsers.CoachB, "Güney Kartalları", TestUsers.PlayerB1);
        var outsider = rivals.Members.Single(m => m.UserId == TestUsers.PlayerB1.Id);

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.CoachA, () =>
            PollAppService.AddCandidatesAsync(poll.Id, new PollCandidatesAddDto([outsider.Id]))));

        exception.Code.ShouldBe(ExceptionCodes.Poll.CandidateNotInTeam);
    }
}
