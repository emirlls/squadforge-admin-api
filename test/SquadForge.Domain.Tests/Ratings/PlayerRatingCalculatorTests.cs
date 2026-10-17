using System;
using System.Collections.Generic;
using System.Linq;
using Shouldly;
using SquadForge.Enums;
using SquadForge.Ratings;
using Xunit;

namespace SquadForge.Ratings;

public class PlayerRatingCalculatorTests
{
    private readonly DefaultPositionRatingWeightProvider _weights = new();
    private readonly PlayerRatingCalculator _calculator = new(new DefaultPositionRatingWeightProvider());

    [Fact]
    public void Position_weights_add_up_to_one()
    {
        foreach (var position in Enum.GetValues<PlayerPosition>())
        {
            _weights.GetWeights(position).Values.Sum().ShouldBe(1m, position.ToString());
        }
    }

    [Fact]
    public void A_clinical_finisher_rates_higher_up_front_than_at_the_back()
    {
        var skills = Profile((SkillAttribute.Finishing, 9), (SkillAttribute.Pace, 8), (SkillAttribute.Defending, 3));

        _calculator.CalculateForPosition(skills, PlayerPosition.Striker)
            .ShouldBeGreaterThan(_calculator.CalculateForPosition(skills, PlayerPosition.CentreBack));
        _calculator.GetBestPosition(skills).ShouldBe(PlayerPosition.Striker);
    }

    [Fact]
    public void Overall_uses_the_primary_position()
    {
        var team = TestData.CreateTeam(players: 1);
        var player = team.Players().Single();
        team.Rate(player, SkillAttribute.Goalkeeping, 9);
        team.UpdateMemberProfile(player.Id, player.DisplayName, 1, PlayerPosition.Goalkeeper, null, null);

        _calculator.CalculateOverall(player)
            .ShouldBe(_calculator.CalculateForPosition(player.GetSkillProfile(), PlayerPosition.Goalkeeper));
    }

    private static IReadOnlyDictionary<SkillAttribute, decimal> Profile(params (SkillAttribute Attribute, decimal Value)[] values)
    {
        var profile = Enum.GetValues<SkillAttribute>().ToDictionary(a => a, _ => 5m);
        foreach (var (attribute, value) in values)
        {
            profile[attribute] = value;
        }

        return profile;
    }
}
