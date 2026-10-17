using System.Security.Claims;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Security.Claims;

namespace SquadForge.Security;

/// <summary>
/// Everybody is <see cref="TestUsers.CoachA"/> unless a test switches user with
/// <c>ICurrentPrincipalAccessor.Change(...)</c> (see <c>SquadForgeTestBase.LoginAs</c>).
/// </summary>
[Dependency(ReplaceServices = true)]
public class FakeCurrentPrincipalAccessor : ThreadCurrentPrincipalAccessor
{
    protected override ClaimsPrincipal GetClaimsPrincipal()
    {
        return TestUsers.CoachA.ToPrincipal();
    }
}
