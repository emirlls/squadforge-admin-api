using SquadForge.Formations;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace SquadForge;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(AbpBlobStoringModule),
    typeof(SquadForgeDomainSharedModule)
)]
public class SquadForgeDomainModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<SquadForgeFormationOptions>(options =>
        {
            options.Formations.AddRange(DefaultFormations.All);
        });
    }
}
