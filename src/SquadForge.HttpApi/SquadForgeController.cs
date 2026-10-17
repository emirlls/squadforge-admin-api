using SquadForge.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace SquadForge;

public abstract class SquadForgeController : AbpControllerBase
{
    protected SquadForgeController()
    {
        LocalizationResource = typeof(SquadForgeResource);
    }
}
