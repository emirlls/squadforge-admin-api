using System;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.PlayerProfiles;
using SquadForge.Repositories.PlayerProfiles;
using Volo.Abp.Domain.Services;

namespace SquadForge.Managers.PlayerProfiles;

public class PlayerProfileManager : DomainService
{
    private readonly IPlayerProfileRepository _profileRepository;

    public PlayerProfileManager(IPlayerProfileRepository profileRepository)
    {
        _profileRepository = profileRepository;
    }

    /// <summary>Every user has a profile from the moment they first change a setting.</summary>
    public async Task<PlayerProfile> GetOrCreateAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _profileRepository.FindByUserIdAsync(userId, cancellationToken)
               ?? await _profileRepository.InsertAsync(
                   new PlayerProfile(GuidGenerator.Create(), userId, CurrentTenant.Id),
                   autoSave: true,
                   cancellationToken);
    }
}
