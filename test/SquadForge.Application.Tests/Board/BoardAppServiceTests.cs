using System;
using System.Linq;
using System.Threading.Tasks;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Dtos.Board;
using SquadForge.Dtos.Teams;
using SquadForge.Enums;
using SquadForge.Security;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Xunit;

namespace SquadForge.Board;

public class BoardAppServiceTests : SquadForgeApplicationTestBase
{
    private const int Istanbul = 34;
    private const int Ankara = 6;

    private static readonly PagedResultRequestDto FirstPage = new();

    private static BoardListingCreateDto SaturdayGame() =>
        new("Cumartesi 21:00, oyuncu arıyoruz", "Bir kaleci, bir de forvet", "Kadıköy", DateTime.UtcNow.AddDays(3), 2, null);

    private async Task<TeamDto> CreateTeamInAsync(int? cityCode)
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1);
        return await AsUserAsync(TestUsers.CoachA, () => TeamAppService.UpdateAsync(team.Id,
            new TeamUpdateDto(team.Name, team.ShortName, null, null, team.PrimaryColor, team.SecondaryColor, cityCode)));
    }

    private Task FollowBoardAsync(TestUser user, int cityCode)
    {
        return AsUserAsync(user, () => BoardPreferenceAppService.UpdateAsync(new BoardPreferencesDto(cityCode, FollowsOpenBoard: true)));
    }

    private Task<BoardListingDto> PublishAsync(TeamDto team)
    {
        return AsUserAsync(TestUsers.CoachA, () => BoardListingAppService.PublishAsync(team.Id, SaturdayGame()));
    }

    private Task<BoardListingDto> ApplyAsync(TestUser user, Guid listingId, bool sharesCard = true)
    {
        return AsUserAsync(user, () => BoardApplicationAppService.ApplyAsync(listingId,
            new BoardApplyDto(29, PlayerPosition.Goalkeeper, "Kaleye geçerim", "0532 123 45 67", sharesCard)));
    }

    [Fact]
    public async Task A_team_needs_a_city_to_publish()
    {
        var team = await CreateTeamInAsync(cityCode: null);

        var exception = await Should.ThrowAsync<BusinessException>(PublishAsync(team));

        exception.Code.ShouldBe(ExceptionCodes.Board.TeamCityRequired);
    }

    [Fact]
    public async Task Players_who_follow_the_board_see_listings_of_their_city_only()
    {
        var team = await CreateTeamInAsync(Istanbul);
        var listing = await PublishAsync(team);
        await FollowBoardAsync(TestUsers.PlayerB1, Istanbul);
        await FollowBoardAsync(TestUsers.CoachB, Ankara);
        await FollowBoardAsync(TestUsers.PlayerA1, Istanbul);

        var istanbul = await AsUserAsync(TestUsers.PlayerB1, () => BoardListingAppService.GetFeedAsync(FirstPage));
        var ankara = await AsUserAsync(TestUsers.CoachB, () => BoardListingAppService.GetFeedAsync(FirstPage));
        var ownTeam = await AsUserAsync(TestUsers.PlayerA1, () => BoardListingAppService.GetFeedAsync(FirstPage));
        var notFollowing = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.PlayerA2, () =>
            BoardListingAppService.GetFeedAsync(FirstPage)));

        var seen = istanbul.Items.ShouldHaveSingleItem();
        seen.Id.ShouldBe(listing.Id);
        seen.CanManage.ShouldBeFalse();
        seen.ApplicationCount.ShouldBeNull();
        ankara.TotalCount.ShouldBe(0);
        ownTeam.TotalCount.ShouldBe(0);
        notFollowing.Code.ShouldBe(ExceptionCodes.Board.FeedNotEnabled);
    }

    [Fact]
    public async Task The_head_coach_reviews_applications_and_the_applicant_sees_the_decision()
    {
        var team = await CreateTeamInAsync(Istanbul);
        var listing = await PublishAsync(team);

        var applied = await ApplyAsync(TestUsers.PlayerB1, listing.Id);
        var applications = await AsUserAsync(TestUsers.CoachA, () => BoardApplicationAppService.GetListAsync(listing.Id));
        var application = applications.Items.ShouldHaveSingleItem();
        var decided = await AsUserAsync(TestUsers.CoachA, () =>
            BoardApplicationAppService.DecideAsync(application.Id, new BoardDecisionDto(Accepted: true)));
        var mine = await AsUserAsync(TestUsers.PlayerB1, () => BoardApplicationAppService.GetMineAsync(FirstPage));
        var coachView = await AsUserAsync(TestUsers.CoachA, () => BoardListingAppService.GetAsync(listing.Id));
        var changeAfterDecision = await Should.ThrowAsync<BusinessException>(ApplyAsync(TestUsers.PlayerB1, listing.Id));

        applied.MyApplication.ShouldNotBeNull().Status.ShouldBe(BoardApplicationStatus.Pending);
        application.DisplayName.ShouldBe("Ferdi Kadıoğlu");
        application.Age.ShouldBe(29);
        application.ContactPhone.ShouldBe("0532 123 45 67");
        application.PlayerCard.ShouldNotBeNull().Teams.ShouldBeEmpty();
        decided.Status.ShouldBe(BoardApplicationStatus.Accepted);
        mine.Items.ShouldHaveSingleItem().MyApplication!.Status.ShouldBe(BoardApplicationStatus.Accepted);
        coachView.CanManage.ShouldBeTrue();
        coachView.ApplicationCount.ShouldBe(1);
        coachView.PendingApplicationCount.ShouldBe(0);
        changeAfterDecision.Code.ShouldBe(ExceptionCodes.Board.ApplicationDecided);
    }

    [Fact]
    public async Task The_player_card_is_shown_only_when_shared()
    {
        var team = await CreateTeamInAsync(Istanbul);
        var listing = await PublishAsync(team);

        await ApplyAsync(TestUsers.PlayerB1, listing.Id, sharesCard: false);
        var applications = await AsUserAsync(TestUsers.CoachA, () => BoardApplicationAppService.GetListAsync(listing.Id));

        applications.Items.ShouldHaveSingleItem().PlayerCard.ShouldBeNull();
    }

    [Fact]
    public async Task Members_cannot_apply_to_their_own_team_and_only_the_coach_sees_applications()
    {
        var team = await CreateTeamInAsync(Istanbul);
        var listing = await PublishAsync(team);

        var ownTeam = await Should.ThrowAsync<BusinessException>(ApplyAsync(TestUsers.PlayerA1, listing.Id));
        var notCoach = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.PlayerA1, () =>
            BoardApplicationAppService.GetListAsync(listing.Id)));

        ownTeam.Code.ShouldBe(ExceptionCodes.Board.OwnTeamListing);
        notCoach.Code.ShouldBe(ExceptionCodes.Team.NotHeadCoach);
    }

    [Fact]
    public async Task A_closed_listing_leaves_the_board_and_takes_no_applications()
    {
        var team = await CreateTeamInAsync(Istanbul);
        var listing = await PublishAsync(team);
        await FollowBoardAsync(TestUsers.PlayerB1, Istanbul);

        var closed = await AsUserAsync(TestUsers.CoachA, () => BoardListingAppService.CloseAsync(listing.Id));
        var feed = await AsUserAsync(TestUsers.PlayerB1, () => BoardListingAppService.GetFeedAsync(FirstPage));
        var exception = await Should.ThrowAsync<BusinessException>(ApplyAsync(TestUsers.PlayerB1, listing.Id));
        var teamListings = await AsUserAsync(TestUsers.PlayerA1, () => BoardListingAppService.GetTeamListAsync(team.Id, FirstPage));

        closed.IsOpen.ShouldBeFalse();
        feed.TotalCount.ShouldBe(0);
        exception.Code.ShouldBe(ExceptionCodes.Board.ListingClosed);
        teamListings.Items.ShouldHaveSingleItem().ApplicationCount.ShouldBeNull();
    }

    [Fact]
    public async Task An_undecided_application_can_be_withdrawn()
    {
        var team = await CreateTeamInAsync(Istanbul);
        var listing = await PublishAsync(team);
        await ApplyAsync(TestUsers.PlayerB1, listing.Id);

        await AsUserAsync(TestUsers.PlayerB1, () => BoardApplicationAppService.WithdrawAsync(listing.Id));
        var applications = await AsUserAsync(TestUsers.CoachA, () => BoardApplicationAppService.GetListAsync(listing.Id));

        applications.Items.ShouldBeEmpty();
    }

    [Fact]
    public async Task Preferences_are_remembered()
    {
        var before = await AsUserAsync(TestUsers.PlayerB1, () => BoardPreferenceAppService.GetAsync());
        await FollowBoardAsync(TestUsers.PlayerB1, Ankara);
        var after = await AsUserAsync(TestUsers.PlayerB1, () => BoardPreferenceAppService.GetAsync());

        before.ShouldBe(new BoardPreferencesDto(null, false));
        after.ShouldBe(new BoardPreferencesDto(Ankara, true));
    }
}
