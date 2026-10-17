using System.Collections.Generic;
using SquadForge.Enums;
using static SquadForge.Enums.PlayerPosition;

namespace SquadForge.Formations;

/// <summary>
/// Formations that ship with the module, from 5-a-side halı saha up to full 11-a-side.
/// Hosts can add their own through <see cref="SquadForgeFormationOptions"/>.
/// </summary>
public static class DefaultFormations
{
    public static IReadOnlyList<FormationDefinition> All { get; } =
    [
        // 5v5 (4 outfield)
        FormationFactory.Create(MatchFormat.FiveASide, [CentreBack], [LeftMidfielder, RightMidfielder], [Striker]),
        FormationFactory.Create(MatchFormat.FiveASide, [CentreBack, CentreBack], [Striker, Striker]),
        FormationFactory.Create(MatchFormat.FiveASide, [CentreBack, CentreBack], [CentralMidfielder], [Striker]),
        FormationFactory.Create(MatchFormat.FiveASide, [CentreBack], [CentralMidfielder], [Striker, Striker]),

        // 6v6 (5 outfield)
        FormationFactory.Create(MatchFormat.SixASide, [CentreBack, CentreBack], [LeftMidfielder, RightMidfielder], [Striker]),
        FormationFactory.Create(MatchFormat.SixASide, [CentreBack, CentreBack], [CentralMidfielder], [Striker, Striker]),
        FormationFactory.Create(MatchFormat.SixASide, [LeftBack, CentreBack, RightBack], [CentralMidfielder], [Striker]),
        FormationFactory.Create(MatchFormat.SixASide, [CentreBack], [LeftMidfielder, RightMidfielder], [Striker, Striker]),

        // 7v7 (6 outfield) - the classic halı saha
        FormationFactory.Create(MatchFormat.SevenASide, [CentreBack, CentreBack], [LeftMidfielder, CentralMidfielder, RightMidfielder], [Striker]),
        FormationFactory.Create(MatchFormat.SevenASide, [LeftBack, CentreBack, RightBack], [CentralMidfielder, CentralMidfielder], [Striker]),
        FormationFactory.Create(MatchFormat.SevenASide, [LeftBack, CentreBack, RightBack], [CentralMidfielder], [Striker, Striker]),
        FormationFactory.Create(MatchFormat.SevenASide, [CentreBack, CentreBack], [CentralMidfielder, CentralMidfielder], [Striker, Striker]),
        FormationFactory.Create(MatchFormat.SevenASide, [CentreBack, CentreBack], [DefensiveMidfielder], [LeftMidfielder, RightMidfielder], [Striker]),

        // 8v8 (7 outfield)
        FormationFactory.Create(MatchFormat.EightASide, [LeftBack, CentreBack, RightBack], [LeftMidfielder, CentralMidfielder, RightMidfielder], [Striker]),
        FormationFactory.Create(MatchFormat.EightASide, [LeftBack, CentreBack, RightBack], [CentralMidfielder, CentralMidfielder], [Striker, Striker]),
        FormationFactory.Create(MatchFormat.EightASide, [CentreBack, CentreBack], [LeftMidfielder, CentralMidfielder, RightMidfielder], [Striker, Striker]),
        FormationFactory.Create(MatchFormat.EightASide, [LeftBack, CentreBack, RightBack], [DefensiveMidfielder], [LeftWinger, Striker, RightWinger]),
        FormationFactory.Create(MatchFormat.EightASide, [CentreBack, CentreBack], [LeftMidfielder, CentralMidfielder, CentralMidfielder, RightMidfielder], [Striker]),

        // 11v11 (10 outfield)
        FormationFactory.Create(MatchFormat.ElevenASide, [LeftBack, CentreBack, CentreBack, RightBack], [LeftMidfielder, CentralMidfielder, CentralMidfielder, RightMidfielder], [Striker, Striker]),
        FormationFactory.Create(MatchFormat.ElevenASide, [LeftBack, CentreBack, CentreBack, RightBack], [CentralMidfielder, DefensiveMidfielder, CentralMidfielder], [LeftWinger, Striker, RightWinger]),
        FormationFactory.Create(MatchFormat.ElevenASide, [LeftBack, CentreBack, CentreBack, RightBack], [DefensiveMidfielder, DefensiveMidfielder], [LeftWinger, AttackingMidfielder, RightWinger], [Striker]),
        FormationFactory.Create(MatchFormat.ElevenASide, [LeftBack, CentreBack, CentreBack, RightBack], [DefensiveMidfielder], [LeftMidfielder, CentralMidfielder, CentralMidfielder, RightMidfielder], [Striker]),
        FormationFactory.Create(MatchFormat.ElevenASide, [LeftBack, CentreBack, CentreBack, RightBack], [LeftMidfielder, CentralMidfielder, CentralMidfielder, RightMidfielder], [CentreForward], [Striker]),
        FormationFactory.Create(MatchFormat.ElevenASide, [LeftBack, CentreBack, CentreBack, RightBack], [LeftMidfielder, CentralMidfielder, DefensiveMidfielder, CentralMidfielder, RightMidfielder], [Striker]),
        FormationFactory.Create(MatchFormat.ElevenASide, [CentreBack, CentreBack, CentreBack], [LeftWingBack, CentralMidfielder, DefensiveMidfielder, CentralMidfielder, RightWingBack], [Striker, Striker]),
        FormationFactory.Create(MatchFormat.ElevenASide, [CentreBack, CentreBack, CentreBack], [LeftMidfielder, CentralMidfielder, CentralMidfielder, RightMidfielder], [LeftWinger, Striker, RightWinger]),
        FormationFactory.Create(MatchFormat.ElevenASide, [LeftWingBack, CentreBack, CentreBack, CentreBack, RightWingBack], [CentralMidfielder, CentralMidfielder, CentralMidfielder], [Striker, Striker]),
        FormationFactory.Create(MatchFormat.ElevenASide, [LeftWingBack, CentreBack, CentreBack, CentreBack, RightWingBack], [LeftMidfielder, CentralMidfielder, CentralMidfielder, RightMidfielder], [Striker])
    ];
}
