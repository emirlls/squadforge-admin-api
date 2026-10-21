using System;
using System.Collections.Generic;
using System.Linq;
using Shouldly;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Formations;
using SquadForge.Ratings;
using Volo.Abp;

namespace SquadForge;

internal static class TestData
{
    public const int MaxSquadSize = 30;

    public static readonly DateTime Now = new(2026, 10, 17, 18, 0, 0, DateTimeKind.Utc);

    public static Team CreateTeam(int players = 0, string name = "Kuzey Yıldızları")
    {
        var team = new Team(Guid.NewGuid(), name, Guid.NewGuid(), Guid.NewGuid(), "Coach", Now);
        for (var i = 1; i <= players; i++)
        {
            team.AddMember(Guid.NewGuid(), Guid.NewGuid(), $"Player {i}", Now, MaxSquadSize);
        }

        return team;
    }

    public static TeamMember Coach(this Team team) => team.Members.Single(m => m.IsHeadCoach);

    public static IReadOnlyList<TeamMember> Players(this Team team) => team.Members.Where(m => !m.IsHeadCoach).ToList();

    public static FormationDefinition Formation(string code) => DefaultFormations.All.Single(f => f.Code == code);

    public static void Rate(this Team team, TeamMember member, SkillAttribute attribute, decimal value, int votes = 3)
    {
        team.ApplySkillRating(member.Id, attribute, new SkillRatingValue(value, votes), new CumulativeAverageSkillRatingStrategy(), Now);
    }

    public static void ShouldFailWith(this Action action, string code)
    {
        Should.Throw<BusinessException>(action).Code.ShouldBe(code);
    }
}
