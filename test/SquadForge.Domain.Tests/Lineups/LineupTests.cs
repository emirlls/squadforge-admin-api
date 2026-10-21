using System;
using System.Collections.Generic;
using System.Linq;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Entities.Lineups;
using SquadForge.Enums;
using Xunit;

namespace SquadForge.Lineups;

public class LineupTests
{
    private static readonly Guid Keeper = Guid.NewGuid();
    private static readonly Guid DefenderA = Guid.NewGuid();
    private static readonly Guid DefenderB = Guid.NewGuid();
    private static readonly Guid Striker = Guid.NewGuid();
    private static readonly Guid Bench = Guid.NewGuid();

    /// <summary>7v7 "2-3-1": 0 GK, 1-2 CB, 3 LM, 4 CM, 5 RM, 6 ST.</summary>
    private static Lineup CreateLineup()
    {
        return new Lineup(Guid.NewGuid(), Guid.NewGuid(), "Plan A", TestData.Formation("7v7-2-3-1"));
    }

    [Fact]
    public void A_new_lineup_has_the_formation_slots_and_is_empty()
    {
        var lineup = CreateLineup();

        lineup.Slots.Select(s => s.Position).ShouldBe(
        [
            PlayerPosition.Goalkeeper,
            PlayerPosition.CentreBack, PlayerPosition.CentreBack,
            PlayerPosition.LeftMidfielder, PlayerPosition.CentralMidfielder, PlayerPosition.RightMidfielder,
            PlayerPosition.Striker
        ]);
        lineup.IsComplete.ShouldBeFalse();
    }

    [Fact]
    public void Moving_a_starter_onto_an_occupied_slot_swaps_the_two_players()
    {
        var lineup = CreateLineup();
        lineup.AssignPlayer(1, DefenderA);
        lineup.AssignPlayer(6, Striker);

        lineup.AssignPlayer(1, Striker);

        lineup.GetSlot(1).TeamMemberId.ShouldBe(Striker);
        lineup.GetSlot(6).TeamMemberId.ShouldBe(DefenderA);
    }

    [Fact]
    public void Bringing_a_bench_player_in_sends_the_occupant_to_the_bench()
    {
        var lineup = CreateLineup();
        lineup.Arrange(new Dictionary<int, Guid?> { [6] = Striker }, [Bench], captainMemberId: null);

        lineup.AssignPlayer(6, Bench);

        lineup.GetSlot(6).TeamMemberId.ShouldBe(Bench);
        lineup.Substitutes.Select(s => s.TeamMemberId).ShouldBe([Striker]);
    }

    [Fact]
    public void A_player_cannot_appear_twice()
    {
        var lineup = CreateLineup();

        Action arrange = () => lineup.Arrange(new Dictionary<int, Guid?> { [1] = DefenderA }, [DefenderA], null);

        arrange.ShouldFailWith(ExceptionCodes.Lineup.DuplicatePlayer);
    }

    [Fact]
    public void The_captain_must_start()
    {
        var lineup = CreateLineup();
        lineup.Arrange(new Dictionary<int, Guid?> { [0] = Keeper }, [Bench], null);

        Action captainOnBench = () => lineup.SetCaptain(Bench);

        captainOnBench.ShouldFailWith(ExceptionCodes.Lineup.CaptainMustBeStarter);
    }

    [Fact]
    public void Changing_formation_keeps_players_whose_position_still_exists()
    {
        var lineup = CreateLineup();
        lineup.Arrange(
            new Dictionary<int, Guid?> { [0] = Keeper, [1] = DefenderA, [2] = DefenderB, [6] = Striker },
            [],
            captainMemberId: Striker);

        // 7v7 "3-2-1": GK, LB, CB, RB, CM, CM, ST
        lineup.ChangeFormation(TestData.Formation("7v7-3-2-1"));

        lineup.FormationCode.ShouldBe("7v7-3-2-1");
        lineup.Slots.Single(s => s.Position == PlayerPosition.Goalkeeper).TeamMemberId.ShouldBe(Keeper);
        lineup.Slots.Single(s => s.Position == PlayerPosition.Striker).TeamMemberId.ShouldBe(Striker);
        lineup.Slots.Single(s => s.Position == PlayerPosition.CentreBack).TeamMemberId.ShouldBe(DefenderA);
        lineup.Slots.Where(s => s.Position.ToString().EndsWith("Back")).Select(s => s.TeamMemberId).ShouldContain(DefenderB);
        lineup.CaptainMemberId.ShouldBe(Striker);
    }

    [Fact]
    public void Shrinking_to_a_smaller_format_moves_extra_starters_to_the_bench()
    {
        var lineup = CreateLineup();
        var starters = Enumerable.Range(0, 7).ToDictionary(i => i, _ => (Guid?)Guid.NewGuid());
        lineup.Arrange(starters, [], null);

        lineup.ChangeFormation(TestData.Formation("5v5-1-2-1"));

        lineup.Slots.Count.ShouldBe(5);
        lineup.IsComplete.ShouldBeTrue();
        lineup.Substitutes.Count.ShouldBe(2);
        lineup.GetMemberIds().ShouldBe(starters.Values.Select(v => v!.Value), ignoreOrder: true);
    }

    [Fact]
    public void A_player_leaving_the_team_is_taken_out_of_the_sheet()
    {
        var lineup = CreateLineup();
        lineup.Arrange(new Dictionary<int, Guid?> { [6] = Striker }, [Bench], captainMemberId: Striker);

        lineup.RemovePlayer(Striker);

        lineup.GetSlot(6).IsEmpty.ShouldBeTrue();
        lineup.CaptainMemberId.ShouldBeNull();
        lineup.Contains(Bench).ShouldBeTrue();
    }
}
