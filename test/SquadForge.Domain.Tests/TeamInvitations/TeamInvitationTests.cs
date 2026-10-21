using System;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Entities.TeamInvitations;
using Xunit;

namespace SquadForge.TeamInvitations;

public class TeamInvitationTests
{
    private static TeamInvitation Create(int? maxUses = null, int validForHours = 24)
    {
        return new TeamInvitation(Guid.NewGuid(), Guid.NewGuid(), "token", TestData.Now.AddHours(validForHours), maxUses);
    }

    [Fact]
    public void Expired_links_cannot_be_used()
    {
        var invitation = Create(validForHours: 1);

        Action use = () => invitation.RegisterUse(TestData.Now.AddHours(2));

        use.ShouldFailWith(ExceptionCodes.TeamInvitation.Expired);
    }

    [Fact]
    public void Revoked_links_cannot_be_used()
    {
        var invitation = Create();
        invitation.Revoke();

        invitation.IsUsableAt(TestData.Now).ShouldBeFalse();
        Action use = () => invitation.RegisterUse(TestData.Now);
        use.ShouldFailWith(ExceptionCodes.TeamInvitation.Revoked);
    }

    [Fact]
    public void Usage_limit_is_enforced()
    {
        var invitation = Create(maxUses: 2);
        invitation.RegisterUse(TestData.Now);
        invitation.RegisterUse(TestData.Now);

        Action third = () => invitation.RegisterUse(TestData.Now);

        third.ShouldFailWith(ExceptionCodes.TeamInvitation.UsageLimitReached);
        invitation.UseCount.ShouldBe(2);
    }

    [Fact]
    public void Links_without_a_limit_can_be_used_until_they_expire()
    {
        var invitation = Create();

        for (var i = 0; i < 50; i++)
        {
            invitation.RegisterUse(TestData.Now);
        }

        invitation.IsUsableAt(TestData.Now).ShouldBeTrue();
    }
}
