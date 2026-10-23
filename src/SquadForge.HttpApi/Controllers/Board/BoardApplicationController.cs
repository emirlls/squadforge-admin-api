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
[Route(SquadForgeRemoteServiceConsts.RoutePrefix + "/board")]
public class BoardApplicationController : SquadForgeController, IBoardApplicationAppService
{
    private readonly IBoardApplicationAppService _boardApplicationAppService;

    public BoardApplicationController(IBoardApplicationAppService boardApplicationAppService)
    {
        _boardApplicationAppService = boardApplicationAppService;
    }

    /// <summary>Applies to an open listing, or updates the application until the head coach decides.</summary>
    [HttpPut("listings/{listingId:guid}/application")]
    [Authorize(BoardPermissions.Apply)]
    public Task<BoardListingDto> ApplyAsync(
        Guid listingId,
        BoardApplyDto input,
        CancellationToken cancellationToken = default)
        => _boardApplicationAppService.ApplyAsync(listingId, input, cancellationToken);

    /// <summary>Withdraws an undecided application.</summary>
    [HttpDelete("listings/{listingId:guid}/application")]
    [Authorize(BoardPermissions.Apply)]
    public Task WithdrawAsync(Guid listingId, CancellationToken cancellationToken = default)
        => _boardApplicationAppService.WithdrawAsync(listingId, cancellationToken);

    /// <summary>The listing's applications. Head coach only.</summary>
    [HttpGet("listings/{listingId:guid}/applications")]
    [Authorize(BoardPermissions.Manage)]
    public Task<ListResultDto<BoardApplicationDto>> GetListAsync(Guid listingId, CancellationToken cancellationToken = default)
        => _boardApplicationAppService.GetListAsync(listingId, cancellationToken);

    /// <summary>Accepts or rejects an application; the applicant is told. Head coach only.</summary>
    [HttpPut("applications/{applicationId:guid}/decision")]
    [Authorize(BoardPermissions.Manage)]
    public Task<BoardApplicationDto> DecideAsync(
        Guid applicationId,
        BoardDecisionDto input,
        CancellationToken cancellationToken = default)
        => _boardApplicationAppService.DecideAsync(applicationId, input, cancellationToken);

    /// <summary>The listings the current user applied to, with their application.</summary>
    [HttpGet("applications/mine")]
    [Authorize(BoardPermissions.Default)]
    public Task<PagedResultDto<BoardListingDto>> GetMineAsync(
        [FromQuery] PagedResultRequestDto input,
        CancellationToken cancellationToken = default)
        => _boardApplicationAppService.GetMineAsync(input, cancellationToken);
}
