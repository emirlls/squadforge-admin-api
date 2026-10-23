using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Dtos.Board;
using SquadForge.Managers.PlayerProfiles;
using SquadForge.Permissions.Board;
using SquadForge.Repositories.PlayerProfiles;
using Volo.Abp.Users;

namespace SquadForge.Services.Board;

[Authorize]
public class BoardPreferenceAppService : SquadForgeAppService, IBoardPreferenceAppService
{
    private readonly IPlayerProfileRepository _profileRepository;
    private readonly PlayerProfileManager _profileManager;

    public BoardPreferenceAppService(IPlayerProfileRepository profileRepository, PlayerProfileManager profileManager)
    {
        _profileRepository = profileRepository;
        _profileManager = profileManager;
    }

    [Authorize(BoardPermissions.Default)]
    public async Task<BoardPreferencesDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var profile = await _profileRepository.FindByUserIdAsync(CurrentUser.GetId(), cancellationToken);
        return new BoardPreferencesDto(profile?.CityCode, profile?.FollowsOpenBoard ?? false);
    }

    [Authorize(BoardPermissions.Default)]
    public async Task<BoardPreferencesDto> UpdateAsync(BoardPreferencesDto input, CancellationToken cancellationToken = default)
    {
        var profile = await _profileManager.GetOrCreateAsync(CurrentUser.GetId(), cancellationToken);

        profile.UpdateBoardPreferences(input.CityCode, input.FollowsOpenBoard);
        await _profileRepository.UpdateAsync(profile, autoSave: true, cancellationToken);

        return new BoardPreferencesDto(profile.CityCode, profile.FollowsOpenBoard);
    }
}
