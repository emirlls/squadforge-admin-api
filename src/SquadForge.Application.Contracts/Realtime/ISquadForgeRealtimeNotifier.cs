using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SquadForge.Realtime;

/// <summary>
/// Pushes live updates to connected clients. The application layer only knows this abstraction;
/// the HttpApi layer implements it with SignalR (WebSocket).
/// </summary>
public interface ISquadForgeRealtimeNotifier
{
    /// <summary>Sends to every connected member of the given teams.</summary>
    Task NotifyTeamsAsync(IReadOnlyCollection<Guid> teamIds, string method, object payload);

    /// <summary>Sends to all connections of a single user.</summary>
    Task NotifyUserAsync(Guid userId, string method, object payload);

    /// <summary>Stops a former member's open connections from receiving the team's updates.</summary>
    Task RemoveUserFromTeamAsync(Guid userId, Guid teamId);
}
