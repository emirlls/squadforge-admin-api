using System;
using System.Linq;
using System.Threading.Tasks;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Dtos.Matches;
using SquadForge.Dtos.ScorePredictions;
using SquadForge.Dtos.Teams;
using SquadForge.Enums;
using SquadForge.Security;
using Volo.Abp;
using Xunit;

namespace SquadForge.ScorePredictions;

public class ScorePredictionAppServiceTests : SquadForgeApplicationTestBase
{
    private async Task<(TeamDto Home, TeamDto Away, MatchDto Match)> ScheduleDerbyAsync()
    {
        var home = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1, TestUsers.PlayerA2);
        var away = await CreateTeamAsync(TestUsers.CoachB, "Güney Kartalları", TestUsers.PlayerB1);
        var match = await ScheduleMatchAsync(home, away);
        return (home, away, match);
    }

    private Task<MatchPredictionsDto> PredictAsync(TestUser user, TeamDto team, Guid matchId, int home, int away)
    {
        return AsUserAsync(user, () =>
            ScorePredictionAppService.SubmitAsync(team.Id, matchId, new ScorePredictionSubmitDto(home, away)));
    }

    private async Task PlayAsync(Guid matchId, int home, int away)
    {
        await AsUserAsync(TestUsers.CoachA, () => MatchAppService.SubmitResultAsync(matchId, new MatchResultSubmitDto(home, away)));
        await AsUserAsync(TestUsers.CoachB, () => MatchAppService.ConfirmResultAsync(matchId));
    }

    [Fact]
    public async Task Teammates_see_each_others_predictions_and_rivals_see_only_their_own_team()
    {
        var (home, away, match) = await ScheduleDerbyAsync();

        await PredictAsync(TestUsers.PlayerA1, home, match.Id, 3, 1);
        await PredictAsync(TestUsers.PlayerA2, home, match.Id, 2, 2);
        await PredictAsync(TestUsers.PlayerA2, home, match.Id, 4, 2);
        await PredictAsync(TestUsers.PlayerB1, away, match.Id, 0, 4);
        var seenByKerem = await AsUserAsync(TestUsers.PlayerA1, () => ScorePredictionAppService.GetAsync(home.Id, match.Id));
        var seenByFerdi = await AsUserAsync(TestUsers.PlayerB1, () => ScorePredictionAppService.GetAsync(away.Id, match.Id));

        seenByKerem.IsOpen.ShouldBeTrue();
        seenByKerem.Side.ShouldBe(MatchSide.Home);
        seenByKerem.MyPrediction.ShouldNotBeNull().HomeScore.ShouldBe(3);
        seenByKerem.Predictions.Count.ShouldBe(2);
        seenByKerem.Predictions.Single(p => p.TeamMemberId != seenByKerem.MyPrediction!.TeamMemberId)
            .ShouldSatisfyAllConditions(p => p.HomeScore.ShouldBe(4), p => p.AwayScore.ShouldBe(2));
        seenByFerdi.Side.ShouldBe(MatchSide.Away);
        seenByFerdi.Predictions.ShouldHaveSingleItem().AwayScore.ShouldBe(4);
    }

    [Fact]
    public async Task Predictions_earn_points_when_the_result_is_confirmed()
    {
        var (home, _, match) = await ScheduleDerbyAsync();
        await PredictAsync(TestUsers.PlayerA1, home, match.Id, 3, 1);
        await PredictAsync(TestUsers.PlayerA2, home, match.Id, 5, 2);
        await PredictAsync(TestUsers.CoachA, home, match.Id, 0, 2);

        await PlayAsync(match.Id, 3, 1);
        var finished = await AsUserAsync(TestUsers.PlayerA1, () =>
            ScorePredictionAppService.GetListAsync(home.Id, new ScorePredictionListInput { Finished = true }));
        var leaderboard = await AsUserAsync(TestUsers.PlayerA2, () => ScorePredictionAppService.GetLeaderboardAsync(home.Id));

        var played = finished.Items.ShouldHaveSingleItem();
        played.IsOpen.ShouldBeFalse();
        played.MyPrediction!.Result.ShouldBe(PredictionResult.ExactScore);
        played.Predictions.Select(p => p.Points).ShouldBe([3, 1, 0]);
        leaderboard.Items.Select(s => (s.Rank, s.DisplayName, s.Points)).ShouldBe(
        [
            (1, "Kerem Aktürkoğlu", ScorePredictionConstants.ExactScorePoints),
            (2, "Uğurcan Çakır", ScorePredictionConstants.CorrectOutcomePoints),
            (3, "Arda Turan", 0)
        ]);
    }

    [Fact]
    public async Task A_reported_score_closes_predictions()
    {
        var (home, _, match) = await ScheduleDerbyAsync();

        await AsUserAsync(TestUsers.CoachA, () => MatchAppService.SubmitResultAsync(match.Id, new MatchResultSubmitDto(2, 2)));
        var exception = await Should.ThrowAsync<BusinessException>(PredictAsync(TestUsers.PlayerA1, home, match.Id, 2, 2));
        var upcoming = await AsUserAsync(TestUsers.PlayerA1, () =>
            ScorePredictionAppService.GetListAsync(home.Id, new ScorePredictionListInput()));

        exception.Code.ShouldBe(ExceptionCodes.ScorePrediction.Closed);
        upcoming.Items.ShouldHaveSingleItem().IsOpen.ShouldBeFalse();
    }

    [Fact]
    public async Task Predictions_open_once_the_opponent_accepts()
    {
        var home = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1);
        var challenge = await AsUserAsync(TestUsers.CoachA, () => MatchAppService.CreateAsync(new MatchCreateDto(
            home.Id, MatchFormat.SevenASide, null, 60, null, null, null)));

        var exception = await Should.ThrowAsync<BusinessException>(PredictAsync(TestUsers.PlayerA1, home, challenge.Id, 1, 0));

        exception.Code.ShouldBe(ExceptionCodes.ScorePrediction.NotOpenYet);
    }

    [Fact]
    public async Task The_computer_forecasts_the_match_from_both_teams_history()
    {
        var (home, away, first) = await ScheduleDerbyAsync();
        await PlayAsync(first.Id, 6, 2);
        var rematch = await ScheduleMatchAsync(home, away);

        var forecast = await AsUserAsync(TestUsers.PlayerA1, () => ScorePredictionAppService.GetForecastAsync(home.Id, rematch.Id));

        forecast.HomeMatchesConsidered.ShouldBe(1);
        forecast.AwayMatchesConsidered.ShouldBe(1);
        forecast.HeadToHeadMatchesConsidered.ShouldBe(1);
        forecast.HomeWinProbability.ShouldBeGreaterThan(forecast.AwayWinProbability);
        (forecast.HomeWinProbability + forecast.DrawProbability + forecast.AwayWinProbability).ShouldBeInRange(0.997m, 1.003m);
    }

    [Fact]
    public async Task Members_of_another_team_cannot_see_the_predictions()
    {
        var (home, _, match) = await ScheduleDerbyAsync();

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.PlayerB1, () =>
            ScorePredictionAppService.GetAsync(home.Id, match.Id)));

        exception.Code.ShouldBe(ExceptionCodes.Team.NotMember);
    }
}
