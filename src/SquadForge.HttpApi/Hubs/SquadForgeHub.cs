using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SquadForge.Constants;
using SquadForge.Realtime;
using SquadForge.Services.Teams;
using Volo.Abp.AspNetCore.SignalR;
using Volo.Abp.Users;

namespace SquadForge.Hubs;

/// <summary>
/// WebSocket endpoint for live updates. On connect the user is subscribed to all their teams;
/// after joining a new team the client calls <see cref="JoinTeam"/>.
/// Server-to-client method names are listed in <see cref="HubConstants.Methods"/>.
/// </summary>
[Authorize]
[HubRoute(HubConstants.Route)]
public class SquadForgeHub : AbpHub
{
    private readonly ITeamAppService _teamAppService;
    private readonly HubConnectionRegistry _connectionRegistry;

    public SquadForgeHub(ITeamAppService teamAppService, HubConnectionRegistry connectionRegistry)
    {
        _teamAppService = teamAppService;
        _connectionRegistry = connectionRegistry;
    }

    public override async Task OnConnectedAsync()
    {
        _connectionRegistry.Add(CurrentUser.GetId(), Context.ConnectionId);

        foreach (var team in await _teamAppService.GetMyTeamsAsync())
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, HubConstants.Groups.Team(team.Id));
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _connectionRegistry.Remove(CurrentUser.GetId(), Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinTeam(Guid teamId)
    {
        var myTeams = await _teamAppService.GetMyTeamsAsync();
        if (myTeams.All(t => t.Id != teamId))
        {
            throw new HubException("You are not a member of this team.");
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, HubConstants.Groups.Team(teamId));
    }

    public Task LeaveTeam(Guid teamId)
    {
        return Groups.RemoveFromGroupAsync(Context.ConnectionId, HubConstants.Groups.Team(teamId));
    }
}
