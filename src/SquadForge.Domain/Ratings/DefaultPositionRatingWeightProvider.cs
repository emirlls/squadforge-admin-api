using System.Collections.Generic;
using SquadForge.Enums;
using Volo.Abp.DependencyInjection;
using static SquadForge.Enums.SkillAttribute;

namespace SquadForge.Ratings;

/// <summary>
/// FIFA-style position weights: a striker lives on finishing, a centre back on defending, and so on.
/// </summary>
public class DefaultPositionRatingWeightProvider : IPositionRatingWeightProvider, ISingletonDependency
{
    private static readonly IReadOnlyDictionary<SkillAttribute, decimal> GoalkeeperWeights =
        Weights((Goalkeeping, 0.70m), (Physicality, 0.10m), (Passing, 0.10m), (Pace, 0.05m), (Defending, 0.05m));

    private static readonly IReadOnlyDictionary<SkillAttribute, decimal> CentreBackWeights =
        Weights((Defending, 0.45m), (Physicality, 0.25m), (Pace, 0.10m), (Passing, 0.10m), (Stamina, 0.10m));

    private static readonly IReadOnlyDictionary<SkillAttribute, decimal> FullBackWeights =
        Weights((Defending, 0.30m), (Pace, 0.25m), (Stamina, 0.20m), (Passing, 0.15m), (Dribbling, 0.10m));

    private static readonly IReadOnlyDictionary<SkillAttribute, decimal> WingBackWeights =
        Weights((Pace, 0.25m), (Stamina, 0.25m), (Defending, 0.20m), (Passing, 0.15m), (Dribbling, 0.15m));

    private static readonly IReadOnlyDictionary<SkillAttribute, decimal> DefensiveMidfielderWeights =
        Weights((Defending, 0.35m), (Passing, 0.25m), (Physicality, 0.20m), (Stamina, 0.20m));

    private static readonly IReadOnlyDictionary<SkillAttribute, decimal> CentralMidfielderWeights =
        Weights((Passing, 0.35m), (Stamina, 0.20m), (Dribbling, 0.15m), (Defending, 0.15m), (Physicality, 0.10m), (Finishing, 0.05m));

    private static readonly IReadOnlyDictionary<SkillAttribute, decimal> AttackingMidfielderWeights =
        Weights((Passing, 0.30m), (Dribbling, 0.30m), (Finishing, 0.25m), (Pace, 0.15m));

    private static readonly IReadOnlyDictionary<SkillAttribute, decimal> WideMidfielderWeights =
        Weights((Pace, 0.25m), (Passing, 0.25m), (Dribbling, 0.25m), (Stamina, 0.25m));

    private static readonly IReadOnlyDictionary<SkillAttribute, decimal> WingerWeights =
        Weights((Dribbling, 0.35m), (Pace, 0.30m), (Finishing, 0.20m), (Passing, 0.15m));

    private static readonly IReadOnlyDictionary<SkillAttribute, decimal> CentreForwardWeights =
        Weights((Finishing, 0.35m), (Dribbling, 0.25m), (Passing, 0.20m), (Pace, 0.20m));

    private static readonly IReadOnlyDictionary<SkillAttribute, decimal> StrikerWeights =
        Weights((Finishing, 0.50m), (Pace, 0.20m), (Physicality, 0.20m), (Dribbling, 0.10m));

    public IReadOnlyDictionary<SkillAttribute, decimal> GetWeights(PlayerPosition position) => position switch
    {
        PlayerPosition.Goalkeeper => GoalkeeperWeights,
        PlayerPosition.CentreBack => CentreBackWeights,
        PlayerPosition.RightBack or PlayerPosition.LeftBack => FullBackWeights,
        PlayerPosition.RightWingBack or PlayerPosition.LeftWingBack => WingBackWeights,
        PlayerPosition.DefensiveMidfielder => DefensiveMidfielderWeights,
        PlayerPosition.CentralMidfielder => CentralMidfielderWeights,
        PlayerPosition.AttackingMidfielder => AttackingMidfielderWeights,
        PlayerPosition.RightMidfielder or PlayerPosition.LeftMidfielder => WideMidfielderWeights,
        PlayerPosition.RightWinger or PlayerPosition.LeftWinger => WingerWeights,
        PlayerPosition.CentreForward => CentreForwardWeights,
        PlayerPosition.Striker => StrikerWeights,
        _ => CentralMidfielderWeights
    };

    private static IReadOnlyDictionary<SkillAttribute, decimal> Weights(params (SkillAttribute Attribute, decimal Weight)[] weights)
    {
        var result = new Dictionary<SkillAttribute, decimal>();
        foreach (var (attribute, weight) in weights)
        {
            result[attribute] = weight;
        }

        return result;
    }
}
