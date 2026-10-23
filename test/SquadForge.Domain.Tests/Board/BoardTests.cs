using System;
using System.Linq;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Entities.Board;
using SquadForge.Entities.PlayerProfiles;
using SquadForge.Enums;
using SquadForge.Etos.Board;
using SquadForge.Models.Board;
using Xunit;

namespace SquadForge.Board;

public class BoardTests
{
    private const int Istanbul = 34;

    private static BoardListing Publish(DateTime? startsAt = null)
    {
        var model = new BoardListingModel("Oyuncu arıyoruz", null, "Kadıköy", startsAt, 2, PositionLine.Goalkeeper);
        return new BoardListing(Guid.NewGuid(), Guid.NewGuid(), Istanbul, model, TestData.Now);
    }

    private static BoardApplicationModel Details(int? age = 27) =>
        new(age, PlayerPosition.Goalkeeper, "Kaleye geçerim", "0532 123 45 67", SharesPlayerCard: true);

    [Fact]
    public void A_listing_closes_at_the_game_time()
    {
        var kickoff = TestData.Now.AddDays(2);
        var listing = Publish(kickoff);

        listing.ExpiresAt.ShouldBe(kickoff);
        listing.IsOpenAt(kickoff.AddMinutes(-1)).ShouldBeTrue();
        listing.IsOpenAt(kickoff).ShouldBeFalse();
    }

    [Fact]
    public void A_listing_without_a_game_time_runs_for_a_fixed_period()
    {
        var listing = Publish();

        listing.ExpiresAt.ShouldBe(TestData.Now.AddDays(BoardConstants.DefaultValidityDays));
    }

    [Fact]
    public void A_closed_listing_takes_no_applications_and_closing_again_changes_nothing()
    {
        var listing = Publish();

        listing.Close(TestData.Now);
        listing.Close(TestData.Now.AddHours(1));

        listing.ClosedAt.ShouldBe(TestData.Now);
        new Action(() => listing.EnsureOpenAt(TestData.Now)).ShouldFailWith(ExceptionCodes.Board.ListingClosed);
    }

    [Fact]
    public void An_application_tells_the_team_and_its_decision_tells_the_applicant()
    {
        var listing = Publish();
        var applicant = Guid.NewGuid();
        var application = new BoardApplication(Guid.NewGuid(), listing, applicant, "Volkan Demirel", Details());

        application.Decide(accepted: true, listing.Title, TestData.Now);

        application.Status.ShouldBe(BoardApplicationStatus.Accepted);
        application.TeamId.ShouldBe(listing.TeamId);
        var events = application.GetDistributedEvents().Select(e => e.EventData).ToList();
        events.OfType<BoardApplicationSubmittedEto>().ShouldHaveSingleItem().TeamId.ShouldBe(listing.TeamId);
        events.OfType<BoardApplicationDecidedEto>().ShouldHaveSingleItem().ApplicantUserId.ShouldBe(applicant);
    }

    [Fact]
    public void A_decided_application_can_no_longer_be_changed()
    {
        var listing = Publish();
        var application = new BoardApplication(Guid.NewGuid(), listing, Guid.NewGuid(), "Volkan Demirel", Details());
        application.Decide(accepted: false, listing.Title, TestData.Now);

        new Action(() => application.Update("Volkan Demirel", Details(30))).ShouldFailWith(ExceptionCodes.Board.ApplicationDecided);
    }

    [Theory]
    [InlineData(BoardConstants.MinAge - 1)]
    [InlineData(BoardConstants.MaxAge + 1)]
    public void An_age_must_be_realistic(int age)
    {
        Should.Throw<ArgumentException>(() =>
            new BoardApplication(Guid.NewGuid(), Publish(), Guid.NewGuid(), "Volkan Demirel", Details(age)));
    }

    [Fact]
    public void Following_the_board_needs_a_city()
    {
        var profile = new PlayerProfile(Guid.NewGuid(), Guid.NewGuid());

        new Action(() => profile.UpdateBoardPreferences(null, followsOpenBoard: true)).ShouldFailWith(ExceptionCodes.Board.CityRequired);
        new Action(() => profile.UpdateBoardPreferences(82, followsOpenBoard: false)).ShouldFailWith(ExceptionCodes.City.Unknown);

        profile.UpdateBoardPreferences(Istanbul, followsOpenBoard: true);
        profile.CityCode.ShouldBe(Istanbul);
        profile.FollowsOpenBoard.ShouldBeTrue();
    }

    [Fact]
    public void A_team_can_only_pick_a_known_city()
    {
        var team = TestData.CreateTeam();

        new Action(() => team.UpdateProfile(team.Name, null, null, null, null, null, 0)).ShouldFailWith(ExceptionCodes.City.Unknown);

        team.UpdateProfile(team.Name, null, null, null, null, null, Istanbul);
        team.CityCode.ShouldBe(Istanbul);
    }
}
