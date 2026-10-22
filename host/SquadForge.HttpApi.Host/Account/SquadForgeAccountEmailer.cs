using System;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using SquadForge.Emailing;
using SquadForge.Localization;
using Volo.Abp.Account.Emailing;
using Volo.Abp.Account.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Emailing;
using Volo.Abp.Identity;
using Volo.Abp.Identity.AspNetCore;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TextTemplating;
using Volo.Abp.UI.Navigation.Urls;

namespace SquadForge.Account;

/// <summary>
/// Sends the password-reset mail with the SquadForge template (greeting by user name, how long the link lasts)
/// instead of ABP's plain one. The link is the same as ABP's, which the web client's reset page reads.
/// </summary>
[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(IAccountEmailer), typeof(AccountEmailer))]
public class SquadForgeAccountEmailer : AccountEmailer
{
    private readonly IStringLocalizer<SquadForgeResource> _localizer;
    private readonly AbpPasswordResetTokenProviderOptions _resetTokenOptions;

    public SquadForgeAccountEmailer(
        IEmailSender emailSender,
        ITemplateRenderer templateRenderer,
        IStringLocalizer<AccountResource> stringLocalizer,
        IAppUrlProvider appUrlProvider,
        ICurrentTenant currentTenant,
        IStringLocalizer<SquadForgeResource> localizer,
        IOptions<AbpPasswordResetTokenProviderOptions> resetTokenOptions
    ) : base(emailSender, templateRenderer, stringLocalizer, appUrlProvider, currentTenant)
    {
        _localizer = localizer;
        _resetTokenOptions = resetTokenOptions.Value;
    }

    public override async Task SendPasswordResetLinkAsync(
        IdentityUser user,
        string resetToken,
        string appName,
        string? returnUrl = null,
        string? returnUrlHash = null)
    {
        var url = await AppUrlProvider.GetResetPasswordUrlAsync(appName);
        var link = $"{url}?userId={user.Id}&{TenantResolverConsts.DefaultTenantKey}={user.TenantId}&resetToken={UrlEncoder.Default.Encode(resetToken)}";
        if (!string.IsNullOrEmpty(returnUrl))
        {
            link += "&returnUrl=" + NormalizeReturnUrl(returnUrl);
        }

        if (!string.IsNullOrEmpty(returnUrlHash))
        {
            link += "&returnUrlHash=" + returnUrlHash;
        }

        var body = await TemplateRenderer.RenderAsync(SquadForgeEmailTemplates.PasswordReset, new
        {
            link,
            user_name = user.UserName,
            valid_hours = (int)Math.Round(_resetTokenOptions.TokenLifespan.TotalHours)
        });

        await EmailSender.SendAsync(user.Email, _localizer["Email:PasswordReset:Subject"], body);
    }
}
