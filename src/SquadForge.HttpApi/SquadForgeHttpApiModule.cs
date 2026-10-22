using Localization.Resources.AbpUi;
using Microsoft.Extensions.DependencyInjection;
using SquadForge.ExceptionHandling;
using SquadForge.Hubs;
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

        // A connection is authorized once, when it opens. Closing it when the access token expires makes the client
        // reconnect with a fresh token, so revoked access and changed team memberships apply within an hour.
        Configure<AbpSignalROptions>(options =>
        {
            options.Hubs.AddOrUpdate<SquadForgeHub>(hub =>
                hub.ConfigureActions.Add(dispatcher => dispatcher.CloseOnAuthenticationExpiration = true));
        });
    }
}
