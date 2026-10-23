using SquadForge.Constants;
using SquadForge.Localization;
using Volo.Abp.Localization;
using Volo.Abp.Settings;

namespace SquadForge.Settings;

public class SquadForgeSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        context.Add(
            Create(SquadForgeSettings.MaxSquadSize, TeamConstants.DefaultMaxSquadSize),
            Create(SquadForgeSettings.MaxCoachedTeamsPerUser, TeamConstants.DefaultMaxCoachedTeamsPerUser),
            Create(SquadForgeSettings.TeamInvitationDefaultValidityHours, TeamInvitationConstants.DefaultValidityHours),
            Create(SquadForgeSettings.MatchInvitationValidityHours, MatchConstants.DefaultInvitationValidityHours),
            Create(SquadForgeSettings.PollMaxDurationHours, PollConstants.DefaultMaxDurationHours),
            Create(SquadForgeSettings.SkillRatingMinimumVotes, SkillRatingConstants.DefaultMinimumVotes),
            Create(SquadForgeSettings.ProfilePhotosEnabled, false)
        );
    }

    private static SettingDefinition Create(string name, int defaultValue) => Create(name, defaultValue.ToString());

    private static SettingDefinition Create(string name, bool defaultValue) => Create(name, defaultValue.ToString().ToLowerInvariant());

    private static SettingDefinition Create(string name, string defaultValue)
    {
        return new SettingDefinition(
            name,
            defaultValue,
            LocalizableString.Create<SquadForgeResource>($"Setting:{name}"),
            isVisibleToClients: true
        );
    }
}
