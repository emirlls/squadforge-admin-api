using System;
using System.Collections.Generic;
using System.Security.Claims;
using Volo.Abp.Security.Claims;

namespace SquadForge.Security;

/// <summary>Two halı saha squads: Team A (coach + 2 players) and Team B (coach + 1 player).</summary>
public static class TestUsers
{
    public static readonly TestUser CoachA = new(Guid.Parse("a0000000-0000-0000-0000-000000000001"), "coach.a", "Arda", "Turan");
    public static readonly TestUser PlayerA1 = new(Guid.Parse("a0000000-0000-0000-0000-000000000002"), "player.a1", "Kerem", "Aktürkoğlu");
    public static readonly TestUser PlayerA2 = new(Guid.Parse("a0000000-0000-0000-0000-000000000003"), "player.a2", "Uğurcan", "Çakır");
    public static readonly TestUser CoachB = new(Guid.Parse("b0000000-0000-0000-0000-000000000001"), "coach.b", "Hakan", "Çalhanoğlu");
    public static readonly TestUser PlayerB1 = new(Guid.Parse("b0000000-0000-0000-0000-000000000002"), "player.b1", "Ferdi", "Kadıoğlu");
}

public sealed record TestUser(Guid Id, string UserName, string Name, string Surname)
{
    public ClaimsPrincipal ToPrincipal()
    {
        return new ClaimsPrincipal(new ClaimsIdentity(
            new List<Claim>
            {
                new(AbpClaimTypes.UserId, Id.ToString()),
                new(AbpClaimTypes.UserName, UserName),
                new(AbpClaimTypes.Name, Name),
                new(AbpClaimTypes.SurName, Surname)
            },
            authenticationType: "Test"));
    }
}
