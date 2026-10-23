using System.Linq;
using System.Threading.Tasks;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Security;
using Xunit;

namespace SquadForge.PlayerCards;

public class PlayerCardAppServiceTests : SquadForgeApplicationTestBase
{
    [Fact]
    public async Task The_profile_card_lists_every_team_the_ratings_come_from()
    {
        await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerB1);
        await CreateTeamAsync(TestUsers.CoachB, "Güney Kartalları");

        var card = await AsUserAsync(TestUsers.PlayerB1, () => PlayerCardAppService.GetMineAsync());
        var coachCard = await AsUserAsync(TestUsers.CoachB, () => PlayerCardAppService.GetMineAsync());

        card.DisplayName.ShouldBe("Ferdi Kadıoğlu");
        card.Teams.ShouldHaveSingleItem().Role.ShouldBe(TeamRole.Player);
        card.SkillRatings.Count.ShouldBe(System.Enum.GetValues<SkillAttribute>().Length);
        card.SkillRatings.ShouldAllBe(r => r.VoteCount == 0 && r.Value == SkillRatingConstants.NeutralRating);
        card.BestPosition.ShouldBeNull();
        coachCard.Teams.ShouldHaveSingleItem().Name.ShouldBe("Güney Kartalları");
    }

    [Fact]
    public async Task A_player_without_a_team_gets_an_empty_card()
    {
        var player = NewPlayers("yalniz", 1).Single();

        var card = await AsUserAsync(player, () => PlayerCardAppService.GetMineAsync());

        card.Teams.ShouldBeEmpty();
        card.PhotoUrl.ShouldBeNull();
    }
}
