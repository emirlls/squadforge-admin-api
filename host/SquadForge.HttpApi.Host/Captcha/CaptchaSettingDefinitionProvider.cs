using SquadForge.Localization;
using Volo.Abp.Localization;
using Volo.Abp.Settings;

namespace SquadForge.Captcha;

/// <summary>
/// The Turnstile site key is public; as a client-visible setting it reaches the web client through the application
/// configuration, so it can be changed on the server (Settings__ environment variable) without a new web build.
/// </summary>
public class CaptchaSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        context.Add(new SettingDefinition(
            CaptchaConstants.SiteKeySetting,
            string.Empty,
            LocalizableString.Create<SquadForgeResource>($"Setting:{CaptchaConstants.SiteKeySetting}"),
            isVisibleToClients: true));
    }
}
