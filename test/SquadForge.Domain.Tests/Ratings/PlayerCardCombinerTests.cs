using System.Linq;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Enums;
using Xunit;

namespace SquadForge.Ratings;

public class PlayerCardCombinerTests
{
    private readonly PlayerCardCombiner _combiner = new(new PlayerRatingCalculator(new DefaultPositionRatingWeightProvider()));

    [Fact]
    public void Ratings_from_several_teams_are_weighted_by_their_votes()
    {
        var weekdayTeam = TestData.CreateTeam(players: 1);
        var weekendTeam = TestData.CreateTeam(players: 1, name: "Güney Kartalları");
        var inWeekday = weekdayTeam.Players()[0];
        var inWeekend = weekendTeam.Players()[0];
        weekdayTeam.Rate(inWeekday, SkillAttribute.Pace, 9m, votes: 3);
        weekendTeam.Rate(inWeekend, SkillAttribute.Pace, 5m, votes: 1);
        weekendTeam.Rate(inWeekend, SkillAttribute.Finishing, 7m, votes: 2);

        var card = _combiner.Combine([inWeekday, inWeekend]);

        card.Skills[SkillAttribute.Pace].ShouldBe(new SkillRatingValue(8m, 4));
        card.Skills[SkillAttribute.Finishing].ShouldBe(new SkillRatingValue(7m, 2));
        card.Skills[SkillAttribute.Defending].ShouldBe(new SkillRatingValue(SkillRatingConstants.NeutralRating, 0));
        card.BestPosition.ShouldNotBeNull();
    }

    [Fact]
    public void An_unrated_player_has_a_neutral_card_without_a_best_position()
    {
        var team = TestData.CreateTeam(players: 1);

        var card = _combiner.Combine([team.Players()[0]]);

        card.Skills.Values.ShouldAllBe(skill => skill.VoteCount == 0);
        card.BestPosition.ShouldBeNull();
        card.OverallRating.ShouldBe(SkillRatingConstants.NeutralRating);
    }

    [Fact]
    public void The_primary_position_comes_from_the_team_that_rated_the_player_most()
    {
        var keeperTeam = TestData.CreateTeam(players: 1);
        var strikerTeam = TestData.CreateTeam(players: 1, name: "Güney Kartalları");
        var asKeeper = keeperTeam.Players()[0];
        var asStriker = strikerTeam.Players()[0];
        keeperTeam.UpdateMemberProfile(asKeeper.Id, asKeeper.DisplayName, null, PlayerPosition.Goalkeeper, null, null);
        strikerTeam.UpdateMemberProfile(asStriker.Id, asStriker.DisplayName, null, PlayerPosition.Striker, null, null);
        keeperTeam.Rate(asKeeper, SkillAttribute.Goalkeeping, 8m, votes: 1);
        strikerTeam.Rate(asStriker, SkillAttribute.Finishing, 8m, votes: 5);

        var card = _combiner.Combine([asKeeper, asStriker]);

        card.PrimaryPosition.ShouldBe(PlayerPosition.Striker);
    }

    [Fact]
    public void A_player_without_teams_still_gets_a_card()
    {
        var card = _combiner.Combine([]);

        card.Skills.Count.ShouldBe(System.Enum.GetValues<SkillAttribute>().Length);
        card.Skills.Values.Sum(skill => skill.VoteCount).ShouldBe(0);
    }
}
