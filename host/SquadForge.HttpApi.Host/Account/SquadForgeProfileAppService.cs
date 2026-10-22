using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Volo.Abp.Account;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace SquadForge.Account;

/// <summary>
/// ABP's profile service, plus a confirmation mail when the e-mail address changes. ABP marks a changed address
/// as unconfirmed, and sign-in requires a confirmed one, so without the mail the user could not sign in again.
/// </summary>
[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(IProfileAppService), typeof(ProfileAppService))]
public class SquadForgeProfileAppService : ProfileAppService
{
    private readonly EmailConfirmationAppService _emailConfirmationAppService;

    public SquadForgeProfileAppService(
        IdentityUserManager userManager,
        IOptions<IdentityOptions> identityOptions,
        EmailConfirmationAppService emailConfirmationAppService
    ) : base(userManager, identityOptions)
    {
        _emailConfirmationAppService = emailConfirmationAppService;
    }

    public override async Task<ProfileDto> UpdateAsync(UpdateProfileDto input)
    {
        var previousEmail = (await UserManager.GetByIdAsync(CurrentUser.GetId())).Email;
        var profile = await base.UpdateAsync(input);

        if (!string.Equals(previousEmail, profile.Email, StringComparison.OrdinalIgnoreCase))
        {
            var user = await UserManager.GetByIdAsync(CurrentUser.GetId());
            if (!user.EmailConfirmed)
            {
                await _emailConfirmationAppService.SendAfterChangeAsync(user);
            }
        }

        return profile;
    }
}
