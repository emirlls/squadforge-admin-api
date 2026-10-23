using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Dtos.PlayerCards;
using SquadForge.Extensions;
using SquadForge.Permissions.Teams;
using SquadForge.PlayerCards;
using Volo.Abp.Users;

namespace SquadForge.Services.PlayerCards;

[Authorize]
public class PlayerCardAppService : SquadForgeAppService, IPlayerCardAppService
{
    private readonly PlayerCardProvider _cardProvider;

    public PlayerCardAppService(PlayerCardProvider cardProvider)
    {
        _cardProvider = cardProvider;
    }

    /// <summary>The ratings come from the teams' votes, so viewing them is part of viewing one's teams.</summary>
    [Authorize(TeamPermissions.Default)]
    public Task<PlayerCardDto> GetMineAsync(CancellationToken cancellationToken = default)
    {
        return _cardProvider.GetAsync(CurrentUser.GetId(), CurrentUser.GetDisplayName(), includeTeams: true, cancellationToken);
    }
}
