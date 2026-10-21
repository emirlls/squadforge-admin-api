using Localization.Resources.AbpUi;
using Microsoft.Extensions.DependencyInjection;
using SquadForge.ExceptionHandling;
using SquadForge.Localization;
using Volo.Abp.AspNetCore.ExceptionHandling;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.SignalR;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

namespace SquadForge;

[DependsOn(
    typeof(SquadForgeApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule),
    typeof(AbpAspNetCoreSignalRModule)
)]
public class SquadForgeHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(SquadForgeHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<SquadForgeResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });

        Configure<AbpExceptionHttpStatusCodeOptions>(options =>
        {
            foreach (var (code, statusCode) in SquadForgeHttpStatusCodes.GetAll())
            {
                options.Map(code, statusCode);
            }
        });
    }
}
