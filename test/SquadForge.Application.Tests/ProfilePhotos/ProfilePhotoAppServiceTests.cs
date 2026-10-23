using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shouldly;
using SquadForge.Blobs;
using SquadForge.Constants;
using SquadForge.Dtos.ProfilePhotos;
using SquadForge.Security;
using Volo.Abp;
using Volo.Abp.Content;
using Xunit;

namespace SquadForge.ProfilePhotos;

public class ProfilePhotoAppServiceTests : SquadForgeApplicationTestBase
{
    private static RemoteStreamContent Photo(byte[] content) => new(new MemoryStream(content), "me.png", "image/png");

    private Task<ProfilePhotoDto> UploadAsync(TestUser user, byte[] content)
    {
        return AsUserAsync(user, () => ProfilePhotoAppService.UploadMineAsync(Photo(content)));
    }

    [Fact]
    public async Task Photos_cannot_be_uploaded_while_the_feature_is_off()
    {
        var exception = await Should.ThrowAsync<BusinessException>(UploadAsync(TestUsers.PlayerA1, TestImages.Png));
        var mine = await AsUserAsync(TestUsers.PlayerA1, () => ProfilePhotoAppService.GetMineAsync());

        exception.Code.ShouldBe(ExceptionCodes.ProfilePhoto.Disabled);
        mine.ShouldBe(new ProfilePhotoDto(IsEnabled: false, PhotoUrl: null));
    }

    [Fact]
    public async Task A_photo_shows_on_the_squad_card_while_the_feature_is_on()
    {
        SwitchProfilePhotos(enabled: true);
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1);

        var uploaded = await UploadAsync(TestUsers.PlayerA1, TestImages.Png);
        var squad = await AsUserAsync(TestUsers.CoachA, () => TeamAppService.GetAsync(team.Id));
        var file = await ProfilePhotoAppService.GetFileAsync(TestUsers.PlayerA1.Id);

        uploaded.IsEnabled.ShouldBeTrue();
        uploaded.PhotoUrl.ShouldNotBeNull().ShouldContain($"/api/squad-forge/users/{TestUsers.PlayerA1.Id}/photo?v=");
        squad.Members.Single(m => m.UserId == TestUsers.PlayerA1.Id).PhotoUrl.ShouldBe(uploaded.PhotoUrl);
        squad.Members.Single(m => m.UserId == TestUsers.CoachA.Id).PhotoUrl.ShouldBeNull();
        file.ContentType.ShouldBe("image/png");
        (await file.GetStream().GetAllBytesAsync()).ShouldBe(TestImages.Png);
    }

    [Fact]
    public async Task Switching_the_feature_off_hides_existing_photos()
    {
        SwitchProfilePhotos(enabled: true);
        var team = await CreateTeamAsync(TestUsers.CoachA, "Kuzey Yıldızları", TestUsers.PlayerA1);
        await UploadAsync(TestUsers.PlayerA1, TestImages.Png);

        SwitchProfilePhotos(enabled: false);
        var squad = await AsUserAsync(TestUsers.CoachA, () => TeamAppService.GetAsync(team.Id));
        var exception = await Should.ThrowAsync<BusinessException>(ProfilePhotoAppService.GetFileAsync(TestUsers.PlayerA1.Id));

        squad.Members.ShouldAllBe(m => m.PhotoUrl == null);
        exception.Code.ShouldBe(ExceptionCodes.ProfilePhoto.NotFound);
    }

    [Fact]
    public async Task A_new_photo_gets_a_new_url_and_users_can_remove_it()
    {
        SwitchProfilePhotos(enabled: true);

        var first = await UploadAsync(TestUsers.PlayerA1, TestImages.Png);
        var second = await UploadAsync(TestUsers.PlayerA1, TestImages.Png);
        await AsUserAsync(TestUsers.PlayerA1, () => ProfilePhotoAppService.DeleteMineAsync());
        var mine = await AsUserAsync(TestUsers.PlayerA1, () => ProfilePhotoAppService.GetMineAsync());

        second.PhotoUrl.ShouldNotBe(first.PhotoUrl);
        mine.PhotoUrl.ShouldBeNull();
    }

    [Fact]
    public async Task Only_real_images_are_accepted()
    {
        SwitchProfilePhotos(enabled: true);

        var exception = await Should.ThrowAsync<BusinessException>(
            UploadAsync(TestUsers.PlayerA1, Encoding.UTF8.GetBytes("<script>alert(1)</script>")));

        exception.Code.ShouldBe(ExceptionCodes.ProfilePhoto.UnsupportedFormat);
    }
}
