using System;
using System.Linq;
using System.Threading.Tasks;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Dtos.Matches;
using SquadForge.Dtos.Polls;
using SquadForge.Dtos.Teams;
using SquadForge.Enums;
using SquadForge.Security;
using Volo.Abp;
using Volo.Abp.Localization;
using Xunit;

namespace SquadForge.Matches;

public class MatchFlowTests : SquadForgeApplicationTestBase
{
    private async Task<MatchDto> ScheduleMatchAsync(TeamDto home, TeamDto away)
    {
        var match = await AsUserAsync(TestUsers.CoachA, () => MatchAppService.CreateAsync(new MatchCreateDto(
            home.Id,
            MatchFormat.FiveASide,
            KickoffAt: null,
            DurationMinutes: 60,
            new MatchVenueDto("Yıldız Halı Saha", "Kadıköy, İstanbul", 40.99, 29.03),
            "Krampon değil halı saha ayakkabısı",
            InvitationValidityHours: null)));

        return await AsUserAsync(TestUsers.CoachB, () =>
            MatchAppService.AcceptInvitationAsync(match.Invitation!.Token, new MatchInvitationAcceptDto(away.Id)));
    }

    [Fact]
    public async Task Two_coaches_set_up_play_and_review_a_match()
    {
        var aPlayers = NewPlayers("a", 4);
        var teamA = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", aPlayers);
        var teamB = await CreateTeamAsync(TestUsers.CoachB, "Güney Kartalları", NewPlayers("b", 4));

        // The home coach creates the challenge and shares the link.
        var created = await AsUserAsync(TestUsers.CoachA, () => MatchAppService.CreateAsync(new MatchCreateDto(
            teamA.Id, MatchFormat.FiveASide, null, 60, new MatchVenueDto("Yıldız Halı Saha", null, null, null), null, null)));
        created.Status.ShouldBe(MatchStatus.AwaitingOpponent);
        created.Invitation.ShouldNotBeNull();

        var preview = await AsUserAsync(TestUsers.CoachB, () => MatchAppService.GetInvitationPreviewAsync(created.Invitation!.Token));
        preview.HomeCoachName.ShouldBe("Arda Turan");
        preview.EligibleTeams.ShouldHaveSingleItem().Id.ShouldBe(teamB.Id);

        // The rival coach accepts and moves the game to another pitch.
        var scheduled = await AsUserAsync(TestUsers.CoachB, () =>
            MatchAppService.AcceptInvitationAsync(created.Invitation!.Token, new MatchInvitationAcceptDto(teamB.Id)));
        scheduled.Status.ShouldBe(MatchStatus.Scheduled);
        scheduled.Invitation.ShouldBeNull();

        var moved = await AsUserAsync(TestUsers.CoachB, () => MatchAppService.UpdateDetailsAsync(scheduled.Id,
            new MatchDetailsUpdateDto(null, 90, new MatchVenueDto("Arena Spor", "Ataşehir", null, null), "Saat 21:00")));
        moved.Venue!.Name.ShouldBe("Arena Spor");
        moved.DurationMinutes.ShouldBe(90);

        // Both sides hand in their team sheets.
        var lineupA = await CreateCompleteLineupAsync(TestUsers.CoachA, teamA, "5v5-1-2-1");
        var lineupB = await CreateCompleteLineupAsync(TestUsers.CoachB, teamB, "5v5-2-2");
        await AsUserAsync(TestUsers.CoachA, () => MatchAppService.SubmitTeamSheetAsync(scheduled.Id, new MatchTeamSheetSubmitDto(lineupA.Id)));
        var withSheets = await AsUserAsync(TestUsers.CoachB, () => MatchAppService.SubmitTeamSheetAsync(scheduled.Id, new MatchTeamSheetSubmitDto(lineupB.Id)));
        withSheets.HomeTeamSheet.Count.ShouldBe(5);
        withSheets.AwayTeamSheet.Count.ShouldBe(5);

        // The score becomes official only when the other coach confirms it.
        var proposed = await AsUserAsync(TestUsers.CoachA, () => MatchAppService.SubmitResultAsync(scheduled.Id, new MatchResultSubmitDto(4, 2)));
        proposed.Status.ShouldBe(MatchStatus.ResultPending);
        var completed = await AsUserAsync(TestUsers.CoachB, () => MatchAppService.ConfirmResultAsync(scheduled.Id));
        completed.Status.ShouldBe(MatchStatus.Completed);
        (completed.HomeScore, completed.AwayScore).ShouldBe((4, 2));

        // Post-match survey on the home side: man of the match, most ambitious, ratings.
        var star = teamA.Members.Single(m => m.UserId == aPlayers[0].Id);
        var review = await AsUserAsync(TestUsers.CoachA, () => PollAppService.CreateMatchReviewAsync(scheduled.Id,
            new MatchReviewPollCreateDto(
                "Maç sonu anketi",
                null,
                DateTime.UtcNow.AddHours(2),
                [
                    new MatchReviewQuestionDto(PollQuestionType.Award, MatchAwardType.ManOfTheMatch, null),
                    new MatchReviewQuestionDto(PollQuestionType.Award, MatchAwardType.MostAmbitious, null),
                    new MatchReviewQuestionDto(PollQuestionType.PerformanceRating, null, null)
                ],
                CandidateMemberIds: null)));
        review.Candidates.Count.ShouldBe(5);

        var motm = review.Questions.Single(q => q.AwardType == MatchAwardType.ManOfTheMatch);
        var rating = review.Questions.Single(q => q.Type == PollQuestionType.PerformanceRating);

        using (CultureHelper.Use("tr"))
        {
            (await AsUserAsync(TestUsers.CoachA, () => PollAppService.GetAsync(review.Id)))
                .Questions.Single(q => q.Id == motm.Id).Title.ShouldBe("Maçın oyuncusu");
        }

        using (CultureHelper.Use("en"))
        {
            (await AsUserAsync(TestUsers.CoachA, () => PollAppService.GetAsync(review.Id)))
                .Questions.Single(q => q.Id == motm.Id).Title.ShouldBe("Man of the match");
        }

        foreach (var voter in new[] { TestUsers.CoachA, aPlayers[1], aPlayers[2], aPlayers[3] })
        {
            await AsUserAsync(voter, () => PollAppService.SubmitBallotAsync(review.Id, new PollBallotSubmitDto(
            [
                new PollAnswerDto(motm.Id, star.Id, null),
                new PollAnswerDto(rating.Id, star.Id, 9)
            ])));
        }

        await AsUserAsync(TestUsers.CoachA, () => PollAppService.CloseAsync(review.Id));

        // Statistics for both teams.
        var statsA = await AsUserAsync(TestUsers.CoachA, () => StatisticsAppService.GetTeamStatisticsAsync(teamA.Id));
        statsA.Record.ShouldBe(new Dtos.Statistics.TeamRecordDto(1, 1, 0, 0, 4, 2, 2, 0, 3, 100m));
        statsA.Form.ShouldBe([MatchOutcome.Win]);
        statsA.AwardLeaders.ShouldHaveSingleItem().TeamMemberId.ShouldBe(star.Id);
        var starStats = statsA.Players.Single(p => p.TeamMemberId == star.Id);
        starStats.ManOfTheMatchAwards.ShouldBe(1);
        starStats.Appearances.ShouldBe(1);
        starStats.AverageMatchRating.ShouldBe(9m);

        var statsB = await AsUserAsync(TestUsers.CoachB, () => StatisticsAppService.GetTeamStatisticsAsync(teamB.Id));
        statsB.Record.Losses.ShouldBe(1);
        statsB.Record.GoalsAgainst.ShouldBe(4);

        var matchStats = await AsUserAsync(TestUsers.CoachB, () => StatisticsAppService.GetMatchStatisticsAsync(scheduled.Id));
        matchStats.Home.Outcome.ShouldBe(MatchOutcome.Win);
        matchStats.Away!.Outcome.ShouldBe(MatchOutcome.Loss);
        matchStats.Home.Awards.Single(a => a.AwardType == MatchAwardType.ManOfTheMatch).Winners.ShouldHaveSingleItem().TeamMemberId.ShouldBe(star.Id);
        matchStats.Home.PlayerRatings.ShouldHaveSingleItem().AverageScore.ShouldBe(9m);
        matchStats.Away.Awards.ShouldBeEmpty();
        matchStats.HeadToHead!.HomeTeamWins.ShouldBe(1);
    }

    [Fact]
    public async Task A_coach_cannot_accept_their_own_challenge_with_another_team()
    {
        var teamA = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları");
        var secondTeam = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları B");
        var match = await AsUserAsync(TestUsers.CoachA, () => MatchAppService.CreateAsync(new MatchCreateDto(
            teamA.Id, MatchFormat.SevenASide, null, null, null, null, null)));

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.CoachA, () =>
            MatchAppService.AcceptInvitationAsync(match.Invitation!.Token, new MatchInvitationAcceptDto(secondTeam.Id))));

        exception.Code.ShouldBe(ExceptionCodes.Match.SameCoachForBothTeams);
    }

    [Fact]
    public async Task Players_cannot_report_the_score()
    {
        var teamA = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1);
        var teamB = await CreateTeamAsync(TestUsers.CoachB, "Güney Kartalları");
        var match = await ScheduleMatchAsync(teamA, teamB);

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.PlayerA1, () =>
            MatchAppService.SubmitResultAsync(match.Id, new MatchResultSubmitDto(10, 0))));

        exception.Code.ShouldBe(ExceptionCodes.Match.NotParticipantCoach);
    }

    [Fact]
    public async Task A_player_cannot_be_on_both_team_sheets()
    {
        var shared = TestUsers.PlayerA1;
        var teamA = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", [.. NewPlayers("a", 3), shared]);
        var teamB = await CreateTeamAsync(TestUsers.CoachB, "Güney Kartalları", [.. NewPlayers("b", 3), shared]);
        var match = await ScheduleMatchAsync(teamA, teamB);

        var lineupA = await CreateCompleteLineupAsync(TestUsers.CoachA, teamA, "5v5-1-2-1");
        var lineupB = await CreateCompleteLineupAsync(TestUsers.CoachB, teamB, "5v5-1-2-1");
        await AsUserAsync(TestUsers.CoachA, () => MatchAppService.SubmitTeamSheetAsync(match.Id, new MatchTeamSheetSubmitDto(lineupA.Id)));

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.CoachB, () =>
            MatchAppService.SubmitTeamSheetAsync(match.Id, new MatchTeamSheetSubmitDto(lineupB.Id))));

        exception.Code.ShouldBe(ExceptionCodes.Match.PlayerInBothTeams);
    }
}
