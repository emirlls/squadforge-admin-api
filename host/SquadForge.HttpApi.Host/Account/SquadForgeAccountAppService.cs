using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SquadForge.Captcha;
using SquadForge.Emailing;
using Volo.Abp.Account;
using Volo.Abp.Account.Emailing;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace SquadForge.Account;

/// <summary>
/// ABP's account service, except that registering and "forgot password" first pass the bot check, and "forgot
/// password" answers the same way for unknown addresses and for requests over the mail limits. The stock version
/// fails with "no user with this email", which lets anyone check who has an account.
/// </summary>
[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(IAccountAppService), typeof(AccountAppService))]
public class SquadForgeAccountAppService : AccountAppService
{
    private const string PasswordResetMail = "password-reset";

    private readonly MailSendLimiter _mailSendLimiter;
    private readonly ICaptchaVerifier _captchaVerifier;

    public SquadForgeAccountAppService(
        IdentityUserManager userManager,
        IIdentityRoleRepository roleRepository,
        IAccountEmailer accountEmailer,
        IdentitySecurityLogManager identitySecurityLogManager,
        IOptions<IdentityOptions> identityOptions,
        MailSendLimiter mailSendLimiter,
        ICaptchaVerifier captchaVerifier
    ) : base(userManager, roleRepository, accountEmailer, identitySecurityLogManager, identityOptions)
    {
        _mailSendLimiter = mailSendLimiter;
        _captchaVerifier = captchaVerifier;
    }

    public override async Task<IdentityUserDto> RegisterAsync(RegisterDto input)
    {
        await _captchaVerifier.EnsureHumanAsync(CaptchaConstants.Actions.Register);
        return await base.RegisterAsync(input);
    }

    public override async Task SendPasswordResetCodeAsync(SendPasswordResetCodeDto input)
    {
        await _captchaVerifier.EnsureHumanAsync(CaptchaConstants.Actions.PasswordReset);

        IdentityUser? user = await UserManager.FindByEmailAsync(input.Email);
        if (user is null || !await _mailSendLimiter.TryAcquireAsync(PasswordResetMail, user.Id))
        {
            return;
        }

        await base.SendPasswordResetCodeAsync(input);
    }
}
