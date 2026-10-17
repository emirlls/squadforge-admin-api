using System.Linq;
using Shouldly;
using SquadForge.Enums;
using SquadForge.Ratings;
using SquadForge.Suggestions;
using Xunit;

namespace SquadForge.Suggestions;

public class LineupSuggestionServiceTests
{
    private readonly LineupSuggestionService _service = new(new PlayerRatingCalculator(new DefaultPositionRatingWeightProvider()));

    [Fact]
    public void Puts_the_keeper_in_goal_and_the_finisher_up_front()
    {
        // 5v5 "1-2-1": GK, CB, LM, RM, ST
        var team = TestData.CreateTeam(players: 5);
        var players = team.Players();
        var keeper = players[0];
        var striker = players[1];

        team.Rate(keeper, SkillAttribute.Goalkeeping, 9);
        team.UpdateMemberProfile(keeper.Id, keeper.DisplayName, 1, PlayerPosition.Goalkeeper, null, null);
        team.Rate(striker, SkillAttribute.Finishing, 10);
        team.Rate(striker, SkillAttribute.Pace, 9);

        var suggestion = _service.Suggest(TestData.Formation("5v5-1-2-1"), team.Members);

        suggestion.Slots.Single(s => s.Position == PlayerPosition.Goalkeeper).TeamMemberId.ShouldBe(keeper.Id);
        suggestion.Slots.Single(s => s.Position == PlayerPosition.Striker).TeamMemberId.ShouldBe(striker.Id);
        suggestion.Slots.ShouldAllBe(s => s.TeamMemberId.HasValue);
        suggestion.SubstituteMemberIds.Count.ShouldBe(1);
    }

    [Fact]
    public void Leaves_positions_open_when_not_enough_players_showed_up()
    {
        var team = TestData.CreateTeam(players: 2);

        var suggestion = _service.Suggest(TestData.Formation("7v7-2-3-1"), team.Members);

        suggestion.Slots.Count(s => s.TeamMemberId.HasValue).ShouldBe(3);
        suggestion.SubstituteMemberIds.ShouldBeEmpty();
        suggestion.TeamStrength.ShouldBeGreaterThan(0);
    }
}
