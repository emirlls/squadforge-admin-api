using System.Linq;
using System.Threading.Tasks;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Dtos.Lineups;
using SquadForge.Enums;
using SquadForge.Security;
using Volo.Abp;
using Xunit;

namespace SquadForge.Lineups;

public class LineupAppServiceTests : SquadForgeApplicationTestBase
{
    [Fact]
    public async Task The_coach_drags_players_between_positions()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", NewPlayers("a", 4));
        var lineup = await CreateCompleteLineupAsync(TestUsers.CoachA, team, "5v5-1-2-1");
        var keeper = lineup.Slots.Single(s => s.Position == PlayerPosition.Goalkeeper);
        var striker = lineup.Slots.Single(s => s.Position == PlayerPosition.Striker);

        var updated = await AsUserAsync(TestUsers.CoachA, () =>
            LineupAppService.AssignSlotAsync(team.Id, lineup.Id, keeper.SlotIndex, new LineupSlotUpdateDto(striker.TeamMemberId)));

        updated.Slots.Single(s => s.SlotIndex == keeper.SlotIndex).TeamMemberId.ShouldBe(striker.TeamMemberId);
        updated.Slots.Single(s => s.SlotIndex == striker.SlotIndex).TeamMemberId.ShouldBe(keeper.TeamMemberId);
        updated.IsComplete.ShouldBeTrue();
        updated.TeamStrength.ShouldBeGreaterThan(0);
    }

    [Fact]
    public async Task The_suggestion_fields_a_full_side_from_the_squad()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", NewPlayers("a", 5));

        var suggestion = await AsUserAsync(TestUsers.CoachA, () =>
            LineupAppService.SuggestAsync(team.Id, new LineupSuggestionRequestDto("5v5-1-2-1", null)));

        suggestion.Slots.Count.ShouldBe(5);
        suggestion.Slots.ShouldAllBe(s => s.TeamMemberId != null);
        suggestion.Substitutes.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Players_cannot_change_the_lineup()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1);
        var lineup = await AsUserAsync(TestUsers.CoachA, () =>
            LineupAppService.CreateAsync(team.Id, new LineupCreateDto("Plan A", "7v7-2-3-1")));

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.PlayerA1, () =>
            LineupAppService.AssignSlotAsync(team.Id, lineup.Id, 0, new LineupSlotUpdateDto(team.Members.First().Id))));

        exception.Code.ShouldBe(ExceptionCodes.Team.NotHeadCoach);
    }

    [Fact]
    public async Task Unknown_formations_are_rejected()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları");

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.CoachA, () =>
            LineupAppService.CreateAsync(team.Id, new LineupCreateDto("Plan X", "9v9-4-4"))));

        exception.Code.ShouldBe(ExceptionCodes.Lineup.FormationNotFound);
    }
}
