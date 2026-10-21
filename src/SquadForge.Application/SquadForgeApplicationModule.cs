using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SquadForge.Links;
using SquadForge.Workers;
using Volo.Abp;
using Volo.Abp.Application;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.DistributedLocking;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;

namespace SquadForge;

[DependsOn(
    typeof(SquadForgeDomainModule),
    typeof(SquadForgeApplicationContractsModule),
    typeof(AbpDddApplicationModule),
    typeof(AbpMapperlyModule),
    typeof(AbpBackgroundWorkersModule),
    typeof(AbpDistributedLockingAbstractionsModule)
)]
public class SquadForgeApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddMapperlyObjectMapper<SquadForgeApplicationModule>();

        var configuration = context.Services.GetConfiguration();
        context.Services.Configure<SquadForgeLinkOptions>(configuration.GetSection(SquadForgeLinkOptions.SectionName));
    }

    public override async Task OnApplicationInitializationAsync(ApplicationInitializationContext context)
    {
        await context.AddBackgroundWorkerAsync<PollClosingWorker>();
    }
}
