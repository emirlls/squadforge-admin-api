using System;
using SquadForge.Enums;

namespace SquadForge.Extensions;

public static class PlayerPositionExtensions
{
    public static PositionLine GetLine(this PlayerPosition position) => position switch
    {
        PlayerPosition.Goalkeeper => PositionLine.Goalkeeper,
        PlayerPosition.RightBack or PlayerPosition.CentreBack or PlayerPosition.LeftBack
            or PlayerPosition.RightWingBack or PlayerPosition.LeftWingBack => PositionLine.Defence,
        PlayerPosition.DefensiveMidfielder or PlayerPosition.CentralMidfielder or PlayerPosition.AttackingMidfielder
            or PlayerPosition.RightMidfielder or PlayerPosition.LeftMidfielder => PositionLine.Midfield,
        PlayerPosition.RightWinger or PlayerPosition.LeftWinger
            or PlayerPosition.CentreForward or PlayerPosition.Striker => PositionLine.Attack,
        _ => throw new ArgumentOutOfRangeException(nameof(position), position, null)
    };

    public static string GetAbbreviation(this PlayerPosition position) => position switch
    {
        PlayerPosition.Goalkeeper => "GK",
        PlayerPosition.RightBack => "RB",
        PlayerPosition.CentreBack => "CB",
        PlayerPosition.LeftBack => "LB",
        PlayerPosition.RightWingBack => "RWB",
        PlayerPosition.LeftWingBack => "LWB",
        PlayerPosition.DefensiveMidfielder => "CDM",
        PlayerPosition.CentralMidfielder => "CM",
        PlayerPosition.AttackingMidfielder => "CAM",
        PlayerPosition.RightMidfielder => "RM",
        PlayerPosition.LeftMidfielder => "LM",
        PlayerPosition.RightWinger => "RW",
        PlayerPosition.LeftWinger => "LW",
        PlayerPosition.CentreForward => "CF",
        PlayerPosition.Striker => "ST",
        _ => throw new ArgumentOutOfRangeException(nameof(position), position, null)
    };
}
