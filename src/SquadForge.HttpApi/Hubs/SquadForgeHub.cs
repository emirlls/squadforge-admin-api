using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SquadForge.Constants;
using SquadForge.Services.Teams;
using Volo.Abp.AspNetCore.SignalR;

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

    public SquadForgeHub(ITeamAppService teamAppService)
    {
        _teamAppService = teamAppService;
    }

    public override async Task OnConnectedAsync()
    {
        foreach (var team in await _teamAppService.GetMyTeamsAsync())
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, HubConstants.Groups.Team(team.Id));
        }

        await base.OnConnectedAsync();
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
