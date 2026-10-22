using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Realtime;

/// <summary>
/// The open hub connections of each user on this API instance. SignalR can only remove connections from a group
/// by connection id, so this is what lets a player who leaves (or is removed from) a team stop receiving its
/// updates right away. Connections on other instances drop out at their next reconnect, which happens at the
/// latest when the access token expires (the hub closes connections with expired tokens).
/// </summary>
public class HubConnectionRegistry : ISingletonDependency
{
    private readonly ConcurrentDictionary<Guid, ConcurrentDictionary<string, byte>> _connections = new();

    public void Add(Guid userId, string connectionId)
    {
        _connections.GetOrAdd(userId, _ => new ConcurrentDictionary<string, byte>())[connectionId] = 0;
    }

    public void Remove(Guid userId, string connectionId)
    {
        if (!_connections.TryGetValue(userId, out var userConnections))
        {
            return;
        }

        userConnections.TryRemove(connectionId, out _);
        if (userConnections.IsEmpty)
        {
            _connections.TryRemove(new KeyValuePair<Guid, ConcurrentDictionary<string, byte>>(userId, userConnections));
        }
    }

    public IReadOnlyList<string> GetConnectionIds(Guid userId)
    {
        return _connections.TryGetValue(userId, out var userConnections) ? userConnections.Keys.ToList() : [];
    }
}
