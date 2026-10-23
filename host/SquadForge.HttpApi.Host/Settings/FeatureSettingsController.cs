using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Permissions.FeatureSettings;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;

namespace SquadForge.Settings;

[Authorize(FeatureSettingPermissions.Default)]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix + "/admin/feature-settings")]
public class FeatureSettingsController : AbpControllerBase, IFeatureSettingsAppService
{
    private readonly IFeatureSettingsAppService _featureSettingsAppService;

    public FeatureSettingsController(IFeatureSettingsAppService featureSettingsAppService)
    {
        _featureSettingsAppService = featureSettingsAppService;
    }

    /// <summary>The current state of the app-wide feature switches. Administrators only.</summary>
    [HttpGet]
    public Task<FeatureSettingsDto> GetAsync() => _featureSettingsAppService.GetAsync();

    /// <summary>Switches features on or off for everyone. Administrators only.</summary>
    [HttpPut]
    [Authorize(FeatureSettingPermissions.Update)]
    public Task<FeatureSettingsDto> UpdateAsync(FeatureSettingsDto input) => _featureSettingsAppService.UpdateAsync(input);
}
