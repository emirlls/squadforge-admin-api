using SquadForge.Constants;
using Volo.Abp.Users;

namespace SquadForge.Extensions;

public static class CurrentUserExtensions
{
    private const string FallbackDisplayName = "Player";

    /// <summary>"Name Surname" from the profile, falling back to the user name.</summary>
    public static string GetDisplayName(this ICurrentUser currentUser)
    {
        var displayName = $"{currentUser.Name} {currentUser.SurName}".TrimToNull()
                          ?? currentUser.UserName.TrimToNull()
                          ?? FallbackDisplayName;

        return displayName.Length > TeamConstants.DisplayNameMaxLength
            ? displayName[..TeamConstants.DisplayNameMaxLength]
            : displayName;
    }
}
