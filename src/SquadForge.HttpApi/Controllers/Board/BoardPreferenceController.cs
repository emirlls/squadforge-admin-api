using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Dtos.Board;
using SquadForge.Permissions.Board;
using SquadForge.Services.Board;
using Volo.Abp;

namespace SquadForge.Controllers.Board;

[Authorize]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix + "/board/preferences")]
public class BoardPreferenceController : SquadForgeController, IBoardPreferenceAppService
{
    private readonly IBoardPreferenceAppService _boardPreferenceAppService;

    public BoardPreferenceController(IBoardPreferenceAppService boardPreferenceAppService)
    {
        _boardPreferenceAppService = boardPreferenceAppService;
    }

    /// <summary>The current user's city and whether they follow the open board there.</summary>
    [HttpGet]
    [Authorize(BoardPermissions.Default)]
    public Task<BoardPreferencesDto> GetAsync(CancellationToken cancellationToken = default)
        => _boardPreferenceAppService.GetAsync(cancellationToken);

    /// <summary>Sets the city and follows or stops following the board; following requires a city.</summary>
    [HttpPut]
    [Authorize(BoardPermissions.Default)]
    public Task<BoardPreferencesDto> UpdateAsync(BoardPreferencesDto input, CancellationToken cancellationToken = default)
        => _boardPreferenceAppService.UpdateAsync(input, cancellationToken);
}
