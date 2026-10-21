using Volo.Abp.Application;
using Volo.Abp.Authorization;
using Volo.Abp.FluentValidation;
using Volo.Abp.Modularity;

namespace SquadForge;

[DependsOn(
    typeof(SquadForgeDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule),
    typeof(AbpFluentValidationModule)
)]
public class SquadForgeApplicationContractsModule : AbpModule
{
}
