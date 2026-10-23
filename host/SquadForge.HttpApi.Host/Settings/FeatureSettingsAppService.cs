using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Permissions.FeatureSettings;
using Volo.Abp.Application.Services;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace SquadForge.Settings;

/// <param name="ProfilePhotosEnabled">Members may upload a profile photo that shows on their squad cards.</param>
public record FeatureSettingsDto(bool ProfilePhotosEnabled);

public interface IFeatureSettingsAppService : IApplicationService
{
    Task<FeatureSettingsDto> GetAsync();

    Task<FeatureSettingsDto> UpdateAsync(FeatureSettingsDto input);
}

/// <summary>
/// App-wide feature switches for administrators. Stored as global settings, which the host's setting management
/// owns; the module only defines and reads them.
/// </summary>
[Authorize(FeatureSettingPermissions.Default)]
public class FeatureSettingsAppService : ApplicationService, IFeatureSettingsAppService
{
    private readonly ISettingManager _settingManager;

    public FeatureSettingsAppService(ISettingManager settingManager)
    {
        _settingManager = settingManager;
    }

    public async Task<FeatureSettingsDto> GetAsync()
    {
        return new FeatureSettingsDto(await SettingProvider.IsTrueAsync(SquadForgeSettings.ProfilePhotosEnabled));
    }

    /// <remarks>
    /// Returns what was stored: the setting cache only picks up the new value once this unit of work completes,
    /// so reading it back here would still show the old one.
    /// </remarks>
    [Authorize(FeatureSettingPermissions.Update)]
    public async Task<FeatureSettingsDto> UpdateAsync(FeatureSettingsDto input)
    {
        await _settingManager.SetGlobalAsync(
            SquadForgeSettings.ProfilePhotosEnabled,
            input.ProfilePhotosEnabled.ToString().ToLowerInvariant());

        return input;
    }
}
