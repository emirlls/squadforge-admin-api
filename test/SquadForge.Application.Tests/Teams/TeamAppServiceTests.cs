using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Dtos.TeamInvitations;
using SquadForge.Dtos.Teams;
using SquadForge.Enums;
using SquadForge.Security;
using Volo.Abp;
using Volo.Abp.Content;
using Xunit;

namespace SquadForge.Teams;

public class TeamAppServiceTests : SquadForgeApplicationTestBase
{
    // Signature, an IHDR chunk and IEND: the smallest structure the upload accepts (CRCs are not checked).
    private static readonly byte[] PngBytes =
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
        0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52, 0, 0, 0, 1, 0, 0, 0, 1, 8, 6, 0, 0, 0, 0, 0, 0, 0,
        0x00, 0x00, 0x00, 0x00, 0x49, 0x45, 0x4E, 0x44, 0, 0, 0, 0
    ];

    [Fact]
    public async Task The_creator_becomes_head_coach_under_their_profile_name()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları");

        var coach = team.Members.ShouldHaveSingleItem();
        coach.DisplayName.ShouldBe("Arda Turan");
        coach.Role.ShouldBe(TeamRole.HeadCoach);

        var myTeams = await AsUserAsync(TestUsers.CoachA, () => TeamAppService.GetMyTeamsAsync());
        myTeams.ShouldHaveSingleItem().MyRole.ShouldBe(TeamRole.HeadCoach);
    }

    [Fact]
    public async Task Friends_join_through_the_invitation_link()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1, TestUsers.PlayerA2);
        var invitation = await AsUserAsync(TestUsers.CoachA, () =>
            InvitationAppService.CreateAsync(team.Id, new TeamInvitationCreateDto(null, null)));

        team.Members.Count.ShouldBe(3);
        invitation.Link.ShouldEndWith($"/join/team/{invitation.Token}");

        var strangerView = await AsUserAsync(TestUsers.PlayerB1, () => InvitationAppService.GetPreviewAsync(invitation.Token));
        strangerView.MemberCount.ShouldBe(3);
        strangerView.HeadCoachName.ShouldBe("Arda Turan");
        strangerView.IsUsable.ShouldBeTrue();
        strangerView.IsAlreadyMember.ShouldBeFalse();

        var memberView = await AsUserAsync(TestUsers.PlayerA1, () => InvitationAppService.GetPreviewAsync(invitation.Token));
        memberView.IsAlreadyMember.ShouldBeTrue();
    }

    [Fact]
    public async Task Reopening_the_link_as_a_member_does_not_burn_a_use()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları");
        var invitation = await AsUserAsync(TestUsers.CoachA, () =>
            InvitationAppService.CreateAsync(team.Id, new TeamInvitationCreateDto(null, MaxUses: 2)));

        await AsUserAsync(TestUsers.PlayerA1, () => InvitationAppService.AcceptAsync(invitation.Token, new TeamInvitationAcceptDto(null, PlayerPosition.LeftWinger)));
        var again = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.PlayerA1, () =>
            InvitationAppService.AcceptAsync(invitation.Token, new TeamInvitationAcceptDto(null, null))));
        var joined = await AsUserAsync(TestUsers.PlayerA2, () =>
            InvitationAppService.AcceptAsync(invitation.Token, new TeamInvitationAcceptDto("Uğur", null)));

        again.Code.ShouldBe(ExceptionCodes.Team.AlreadyMember);
        joined.Members.Count.ShouldBe(3);
        joined.Members.Single(m => m.UserId == TestUsers.PlayerA1.Id).PrimaryPosition.ShouldBe(PlayerPosition.LeftWinger);
        joined.Members.Single(m => m.UserId == TestUsers.PlayerA2.Id).DisplayName.ShouldBe("Uğur");
    }

    [Fact]
    public async Task Only_the_head_coach_edits_the_team()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1);

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.PlayerA1, () =>
            TeamAppService.UpdateAsync(team.Id, new TeamUpdateDto("Hacked FC", null, null, null, null, null))));

        exception.Code.ShouldBe(ExceptionCodes.Team.NotHeadCoach);
    }

    [Fact]
    public async Task Players_edit_their_own_card_but_not_a_teammates()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1, TestUsers.PlayerA2);
        var me = team.Members.Single(m => m.UserId == TestUsers.PlayerA1.Id);
        var teammate = team.Members.Single(m => m.UserId == TestUsers.PlayerA2.Id);

        var updated = await AsUserAsync(TestUsers.PlayerA1, () => TeamAppService.UpdateMemberAsync(team.Id, me.Id,
            new TeamMemberUpdateDto("Kerem", 7, PlayerPosition.LeftWinger, PlayerPosition.Striker, PreferredFoot.Right)));
        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.PlayerA1, () =>
            TeamAppService.UpdateMemberAsync(team.Id, teammate.Id, new TeamMemberUpdateDto("Benchwarmer", null, null, null, null))));

        updated.ShirtNumber.ShouldBe(7);
        exception.Code.ShouldBe(ExceptionCodes.Team.NotHeadCoach);
    }

    [Fact]
    public async Task The_logo_is_checked_stored_and_served_with_its_type()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları");

        var updated = await AsUserAsync(TestUsers.CoachA, () =>
            TeamAppService.UploadLogoAsync(team.Id, new RemoteStreamContent(new MemoryStream(PngBytes), "logo.png", "image/png")));
        var logo = await TeamAppService.GetLogoAsync(team.Id);

        updated.LogoUrl.ShouldNotBeNull();
        updated.LogoUrl.ShouldContain($"/api/squad-forge/teams/{team.Id}/logo?v=");
        logo.ContentType.ShouldBe("image/png");
        (await logo.GetStream().GetAllBytesAsync()).ShouldBe(PngBytes);
    }

    [Fact]
    public async Task Files_that_are_not_images_are_rejected_whatever_their_name()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları");
        var fake = new RemoteStreamContent(new MemoryStream(Encoding.UTF8.GetBytes("<script>")), "logo.png", "image/png");

        var exception = await Should.ThrowAsync<BusinessException>(AsUserAsync(TestUsers.CoachA, () =>
            TeamAppService.UploadLogoAsync(team.Id, fake)));

        exception.Code.ShouldBe(ExceptionCodes.TeamLogo.UnsupportedFormat);
    }

    [Fact]
    public async Task A_player_who_leaves_disappears_from_the_lineups()
    {
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", NewPlayers("a", 4));
        var lineup = await CreateCompleteLineupAsync(TestUsers.CoachA, team, "5v5-1-2-1");
        var leaver = lineup.Slots.Last();
        var leaverUserId = team.Members.Single(m => m.Id == leaver.TeamMemberId).UserId;

        await AsUserAsync(new TestUser(leaverUserId, "leaver", "Leaving", "Player"), () => TeamAppService.LeaveAsync(team.Id));

        var after = await AsUserAsync(TestUsers.CoachA, () => LineupAppService.GetAsync(team.Id, lineup.Id));
        after.Slots.Single(s => s.SlotIndex == leaver.SlotIndex).TeamMemberId.ShouldBeNull();
        after.IsComplete.ShouldBeFalse();
    }
}
