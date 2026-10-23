using Volo.Abp.Authorization.Permissions;

namespace SquadForge.Permissions.ScorePredictions;

public class ScorePredictionPermissionDefinitionProvider : SquadForgePermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            ScorePredictionPermissions.GroupName,
            ScorePredictionPermissions.Default,
            ScorePredictionPermissions.Predict
        );
    }
}
