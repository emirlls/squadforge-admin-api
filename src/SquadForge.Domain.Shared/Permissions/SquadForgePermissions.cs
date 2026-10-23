using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Permissions.AttendancePolls;
using SquadForge.Permissions.Board;
using SquadForge.Permissions.FeatureSettings;
using SquadForge.Permissions.ProfilePhotos;
using SquadForge.Permissions.ScorePredictions;
using SquadForge.Permissions.Lineups;
using SquadForge.Permissions.Matches;
using SquadForge.Permissions.Polls;
using SquadForge.Permissions.Statistics;
using SquadForge.Permissions.TeamInvitations;
using SquadForge.Permissions.Teams;
using Volo.Abp.Reflection;

namespace SquadForge.Permissions;

/// <summary>
/// Platform-level permissions, one group per feature. They decide which actions a user may call at all;
/// who may do it on a given team (head coach vs player) is still decided by the domain rules.
/// </summary>
public static class SquadForgePermissions
{
    public const string Prefix = "SquadForge";

    private static readonly Type[] FeaturePermissionTypes =
    [
        typeof(TeamPermissions),
        typeof(TeamInvitationPermissions),
        typeof(LineupPermissions),
        typeof(PollPermissions),
        typeof(MatchPermissions),
        typeof(StatisticsPermissions),
        typeof(AttendancePollPermissions),
        typeof(ScorePredictionPermissions),
        typeof(ProfilePhotoPermissions),
        typeof(FeatureSettingPermissions),
        typeof(BoardPermissions)
    ];

    /// <summary>Granted to administrators only, never to the default player role.</summary>
    private static readonly string[] AdministrationPermissions =
    [
        TeamPermissions.ViewAll,
        FeatureSettingPermissions.Default,
        FeatureSettingPermissions.Update
    ];

    public static IReadOnlyList<string> GetAll()
    {
        return FeaturePermissionTypes
            .SelectMany(ReflectionHelper.GetPublicConstantsRecursively)
            .Where(IsPermissionName)
            .ToList();
    }

    /// <summary>Everything a regular player needs to use the app.</summary>
    public static IReadOnlyList<string> GetPlayerPermissions()
    {
        return GetAll().Except(AdministrationPermissions).ToList();
    }

    /// <summary>Permission names are <c>SquadForge.{Feature}.{Type}</c>; group names (<c>SquadForge.{Feature}</c>) are skipped.</summary>
    private static bool IsPermissionName(string name) => name.Count(c => c == '.') == 2;
}
