using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Realtime;

/// <summary>Used when no realtime transport is installed (background services, tests).</summary>
[Dependency(TryRegister = true)]
public class NullSquadForgeRealtimeNotifier : ISquadForgeRealtimeNotifier, ISingletonDependency
{
    public Task NotifyTeamsAsync(IReadOnlyCollection<Guid> teamIds, string method, object payload) => Task.CompletedTask;

    public Task NotifyUserAsync(Guid userId, string method, object payload) => Task.CompletedTask;

    public Task RemoveUserFromTeamAsync(Guid userId, Guid teamId) => Task.CompletedTask;
}
