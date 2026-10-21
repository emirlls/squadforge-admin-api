using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using SquadForge.Constants;
using SquadForge.Hubs;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Realtime;

/// <summary>
/// SignalR transport for <see cref="ISquadForgeRealtimeNotifier"/>. With the Redis backplane configured in
/// the host, a message sent from any API instance reaches clients connected to every instance.
/// </summary>
[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(ISquadForgeRealtimeNotifier))]
public class SignalRSquadForgeRealtimeNotifier : ISquadForgeRealtimeNotifier, ITransientDependency
{
    private readonly IHubContext<SquadForgeHub> _hubContext;

    public SignalRSquadForgeRealtimeNotifier(IHubContext<SquadForgeHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task NotifyTeamsAsync(IReadOnlyCollection<Guid> teamIds, string method, object payload)
    {
        if (teamIds.Count == 0)
        {
            return Task.CompletedTask;
        }

        var groups = teamIds.Select(HubConstants.Groups.Team).ToList();
        return _hubContext.Clients.Groups(groups).SendAsync(method, payload);
    }

    public Task NotifyUserAsync(Guid userId, string method, object payload)
    {
        return _hubContext.Clients.User(userId.ToString()).SendAsync(method, payload);
    }
}
