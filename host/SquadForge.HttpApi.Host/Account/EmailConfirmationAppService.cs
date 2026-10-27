using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using SquadForge.Captcha;
using SquadForge.Constants;
using SquadForge.Emailing;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Auditing;
using Volo.Abp.Identity;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace SquadForge.Account;

public class SendEmailConfirmationDto
{
    [Required]
    [StringLength(256)]
    public string UserNameOrEmail { get; set; } = default!;

    /// <summary>Relative path of the web client to come back to after confirming (e.g. an invitation).</summary>
    [StringLength(512)]
    public string? ReturnUrl { get; set; }
}

public class ConfirmEmailDto
{
    [Required]
    public Guid UserId { get; set; }

    [Required]
    [DisableAuditing]
    public string Token { get; set; } = default!;
}

public interface IEmailConfirmationAppService : IApplicationService
{
    Task SendAsync(SendEmailConfirmationDto input);

    Task ConfirmAsync(ConfirmEmailDto input);
}

/// <summary>
/// E-mail confirmation, which ABP's open-source account module does not have. Sign-in requires a confirmed
/// address (Abp.Identity.SignIn.RequireConfirmedEmail), so a new user confirms first. The web client asks for the
/// mail right after registering, passing the page to return to; the server does not send one on its own, or the
/// mail limiter would swallow the client's request that carries the return path.
/// </summary>
public class EmailConfirmationAppService : ApplicationService, IEmailConfirmationAppService
{
    private const string EmailConfirmationMail = "email-confirmation";

    private readonly IdentityUserManager _userManager;
    private readonly SquadForgeAccountEmailer _accountEmailer;
    private readonly MailSendLimiter _mailSendLimiter;
    private readonly ICaptchaVerifier _captchaVerifier;

    public EmailConfirmationAppService(
        IdentityUserManager userManager,
        SquadForgeAccountEmailer accountEmailer,
        MailSendLimiter mailSendLimiter,
        ICaptchaVerifier captchaVerifier)
    {
        _userManager = userManager;
        _accountEmailer = accountEmailer;
        _mailSendLimiter = mailSendLimiter;
        _captchaVerifier = captchaVerifier;
    }

    /// <summary>
    /// Answers the same way for unknown users, confirmed addresses and requests over the mail limits, so it
    /// cannot be used to find out who has an account.
    /// </summary>
    public virtual async Task SendAsync(SendEmailConfirmationDto input)
    {
        await _captchaVerifier.EnsureHumanAsync(CaptchaConstants.Actions.EmailConfirmation);

        var user = await _userManager.FindByEmailAsync(input.UserNameOrEmail)
                   ?? await _userManager.FindByNameAsync(input.UserNameOrEmail);
        if (user is null || user.EmailConfirmed || !await _mailSendLimiter.TryAcquireAsync(EmailConfirmationMail, user.Id))
        {
            return;
        }

        await SendLinkAsync(user, input.ReturnUrl);
    }

    /// <summary>Also succeeds for an address that is already confirmed, so opening the link twice is harmless.</summary>
    public virtual async Task ConfirmAsync(ConfirmEmailDto input)
    {
        var user = await _userManager.FindByIdAsync(input.UserId.ToString())
                   ?? throw new BusinessException(ExceptionCodes.Account.InvalidEmailConfirmationLink);
        if (user.EmailConfirmed)
        {
            return;
        }

        var result = await _userManager.ConfirmEmailAsync(user, input.Token);
        if (!result.Succeeded)
        {
            throw new BusinessException(ExceptionCodes.Account.InvalidEmailConfirmationLink);
        }
    }

    /// <summary>For flows that have just made an address unconfirmed (a changed profile e-mail).</summary>
    public virtual async Task SendAfterChangeAsync(IdentityUser user)
    {
        if (await _mailSendLimiter.TryAcquireAsync(EmailConfirmationMail, user.Id))
        {
            await SendLinkAsync(user, returnUrl: null);
        }
    }

    private async Task SendLinkAsync(IdentityUser user, string? returnUrl)
    {
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        await _accountEmailer.SendEmailConfirmationLinkAsync(user, token, IsLocalPath(returnUrl) ? returnUrl : null);
    }

    /// <summary>Only paths of the web client itself; anything else would turn the mail into an open redirect.</summary>
    private static bool IsLocalPath(string? value)
    {
        return !string.IsNullOrEmpty(value)
               && value[0] == '/'
               && (value.Length == 1 || (value[1] != '/' && value[1] != '\\'))
               && value.IndexOfAny(['\t', '\r', '\n']) < 0;
    }
}
