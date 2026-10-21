using SquadForge.Localization;
using Volo.Abp.Application.Services;

namespace SquadForge;

public abstract class SquadForgeAppService : ApplicationService
{
    protected SquadForgeAppService()
    {
        LocalizationResource = typeof(SquadForgeResource);
        ObjectMapperContext = typeof(SquadForgeApplicationModule);
    }
}
