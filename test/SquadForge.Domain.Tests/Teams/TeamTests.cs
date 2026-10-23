using System;
using System.Linq;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Etos.Teams;
using Xunit;

namespace SquadForge.Teams;

public class TeamTests
{
    [Fact]
    public void Creator_becomes_the_head_coach()
    {
        var team = TestData.CreateTeam();

        var coach = team.Members.ShouldHaveSingleItem();
        coach.Role.ShouldBe(TeamRole.HeadCoach);
        team.HeadCoachUserId.ShouldBe(coach.UserId);
    }

    [Fact]
    public void A_user_cannot_join_the_same_team_twice()
    {
        var team = TestData.CreateTeam();
        var userId = Guid.NewGuid();
        team.AddMember(Guid.NewGuid(), userId, "Kerem", TestData.Now, TestData.MaxSquadSize);

        Action join = () => team.AddMember(Guid.NewGuid(), userId, "Kerem", TestData.Now, TestData.MaxSquadSize);

        join.ShouldFailWith(ExceptionCodes.Team.AlreadyMember);
    }

    [Fact]
    public void Squad_size_is_limited()
    {
        var team = TestData.CreateTeam(players: 1);

        Action join = () => team.AddMember(Guid.NewGuid(), Guid.NewGuid(), "Late comer", TestData.Now, maxSquadSize: 2);

        join.ShouldFailWith(ExceptionCodes.Team.SquadIsFull);
    }

    [Fact]
    public void Joining_publishes_a_member_joined_event()
    {
        var team = TestData.CreateTeam();

        var member = team.AddMember(Guid.NewGuid(), Guid.NewGuid(), "Kerem", TestData.Now, TestData.MaxSquadSize);

        team.GetDistributedEvents()
            .Select(e => e.EventData)
            .OfType<TeamMemberJoinedEto>()
            .ShouldContain(e => e.MemberId == member.Id && e.DisplayName == "Kerem");
    }

    [Fact]
    public void Shirt_numbers_are_unique_within_a_team()
    {
        var team = TestData.CreateTeam(players: 2);
        var (first, second) = (team.Players()[0], team.Players()[1]);
        team.UpdateMemberProfile(first.Id, first.DisplayName, 10, PlayerPosition.AttackingMidfielder, null, PreferredFoot.Left);

        Action takeTen = () => team.UpdateMemberProfile(second.Id, second.DisplayName, 10, null, null, null);

        takeTen.ShouldFailWith(ExceptionCodes.Team.ShirtNumberTaken);
    }

    [Fact]
    public void The_head_coach_has_to_hand_over_the_role_before_leaving()
    {
        var team = TestData.CreateTeam(players: 1);

        Action leave = () => team.Leave(team.HeadCoachUserId);

        leave.ShouldFailWith(ExceptionCodes.Team.HeadCoachCannotLeave);
    }

    [Fact]
    public void The_head_coach_cannot_be_released()
    {
        var team = TestData.CreateTeam(players: 1);

        Action remove = () => team.RemoveMember(team.Coach().Id);

        remove.ShouldFailWith(ExceptionCodes.Team.CannotRemoveHeadCoach);
    }

    [Fact]
    public void Transferring_the_role_swaps_head_coach_and_player()
    {
        var team = TestData.CreateTeam(players: 1);
        var oldCoach = team.Coach();
        var newCoach = team.Players().Single();

        team.TransferHeadCoach(newCoach.Id);

        team.HeadCoachUserId.ShouldBe(newCoach.UserId);
        newCoach.Role.ShouldBe(TeamRole.HeadCoach);
        oldCoach.Role.ShouldBe(TeamRole.Player);
    }

    [Fact]
    public void A_player_can_leave_and_is_reported_as_not_removed()
    {
        var team = TestData.CreateTeam(players: 1);
        var player = team.Players().Single();

        team.Leave(player.UserId);

        team.IsMember(player.UserId).ShouldBeFalse();
        team.GetDistributedEvents()
            .Select(e => e.EventData)
            .OfType<TeamMemberLeftEto>()
            .ShouldContain(e => e.MemberId == player.Id && !e.WasRemoved);
    }

    [Fact]
    public void Colors_must_be_hex_codes()
    {
        var team = TestData.CreateTeam();

        Action update = () => team.UpdateProfile("Kuzey Yıldızları", "KYS", null, null, "blue", null, null);

        update.ShouldFailWith(ExceptionCodes.Team.InvalidColor);
    }

    [Fact]
    public void Unrated_skills_are_neutral_and_votes_raise_them()
    {
        var team = TestData.CreateTeam(players: 1);
        var player = team.Players().Single();

        player.GetSkillProfile()[SkillAttribute.Pace].ShouldBe(SkillRatingConstants.NeutralRating);

        team.Rate(player, SkillAttribute.Pace, 9);

        player.GetSkillProfile()[SkillAttribute.Pace].ShouldBe(9);
    }
}
