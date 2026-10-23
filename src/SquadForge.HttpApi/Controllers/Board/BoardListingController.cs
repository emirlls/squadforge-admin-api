using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Dtos.Board;
using SquadForge.Permissions.Board;
using SquadForge.Services.Board;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace SquadForge.Controllers.Board;

[Authorize]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix)]
public class BoardListingController : SquadForgeController, IBoardListingAppService
{
    private readonly IBoardListingAppService _boardListingAppService;

    public BoardListingController(IBoardListingAppService boardListingAppService)
    {
        _boardListingAppService = boardListingAppService;
    }

    /// <summary>Open listings of teams in the current user's city. Requires following the board.</summary>
    [HttpGet("board/listings")]
    [Authorize(BoardPermissions.Default)]
    public Task<PagedResultDto<BoardListingDto>> GetFeedAsync(
        [FromQuery] PagedResultRequestDto input,
        CancellationToken cancellationToken = default)
        => _boardListingAppService.GetFeedAsync(input, cancellationToken);

    [HttpGet("board/listings/{id:guid}")]
    [Authorize(BoardPermissions.Default)]
    public Task<BoardListingDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => _boardListingAppService.GetAsync(id, cancellationToken);

    /// <summary>All listings of the team, for its members.</summary>
    [HttpGet("teams/{teamId:guid}/board/listings")]
    [Authorize(BoardPermissions.Default)]
    public Task<PagedResultDto<BoardListingDto>> GetTeamListAsync(
        Guid teamId,
        [FromQuery] PagedResultRequestDto input,
        CancellationToken cancellationToken = default)
        => _boardListingAppService.GetTeamListAsync(teamId, input, cancellationToken);

    /// <summary>Publishes a listing in the team's city. Head coach only; the team needs a city.</summary>
    [HttpPost("teams/{teamId:guid}/board/listings")]
    [Authorize(BoardPermissions.Manage)]
    public Task<BoardListingDto> PublishAsync(
        Guid teamId,
        BoardListingCreateDto input,
        CancellationToken cancellationToken = default)
        => _boardListingAppService.PublishAsync(teamId, input, cancellationToken);

    /// <summary>Takes the listing off the board. Head coach only.</summary>
    [HttpPost("board/listings/{id:guid}/close")]
    [Authorize(BoardPermissions.Manage)]
    public Task<BoardListingDto> CloseAsync(Guid id, CancellationToken cancellationToken = default)
        => _boardListingAppService.CloseAsync(id, cancellationToken);
}
