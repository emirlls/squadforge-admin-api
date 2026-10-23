using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Dtos.PlayerCards;
using SquadForge.Permissions.Teams;
using SquadForge.Services.PlayerCards;
using Volo.Abp;

namespace SquadForge.Controllers.PlayerCards;

[Authorize]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix)]
public class PlayerCardController : SquadForgeController, IPlayerCardAppService
{
    private readonly IPlayerCardAppService _playerCardAppService;

    public PlayerCardController(IPlayerCardAppService playerCardAppService)
    {
        _playerCardAppService = playerCardAppService;
    }

    /// <summary>The current user's overall player card from the votes of all their teams.</summary>
    [HttpGet("profile/player-card")]
    [Authorize(TeamPermissions.Default)]
    public Task<PlayerCardDto> GetMineAsync(CancellationToken cancellationToken = default)
        => _playerCardAppService.GetMineAsync(cancellationToken);
}
