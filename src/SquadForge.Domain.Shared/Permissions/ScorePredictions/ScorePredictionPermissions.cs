using SquadForge.Constants;

namespace SquadForge.Permissions.ScorePredictions;

public static class ScorePredictionPermissions
{
    public const string GroupName = $"{SquadForgePermissions.Prefix}.ScorePredictions";

    /// <summary>View the team's predictions, the leaderboard and the smart forecast.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Predict the score of the team's upcoming matches.</summary>
    public const string Predict = $"{GroupName}.{PermissionTypes.Predict}";
}
