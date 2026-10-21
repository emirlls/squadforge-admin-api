using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Dtos.Lineups;
using SquadForge.Permissions.Lineups;
using SquadForge.Services.Lineups;
using Volo.Abp;

namespace SquadForge.Controllers.Lineups;

[Authorize]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix + "/teams/{teamId:guid}/lineups")]
public class LineupController : SquadForgeController, ILineupAppService
{
    private readonly ILineupAppService _lineupAppService;

    public LineupController(ILineupAppService lineupAppService)
    {
        _lineupAppService = lineupAppService;
    }

    /// <summary>The team's saved lineups (plan A, plan B ...).</summary>
    [HttpGet]
    [Authorize(LineupPermissions.Default)]
    public Task<List<LineupSummaryDto>> GetListAsync(Guid teamId, CancellationToken cancellationToken = default)
        => _lineupAppService.GetListAsync(teamId, cancellationToken);

    /// <summary>A lineup on the pitch: slots with coordinates, players, ratings, bench and captain.</summary>
    [HttpGet("{lineupId:guid}")]
    [Authorize(LineupPermissions.Default)]
    public Task<LineupDto> GetAsync(Guid teamId, Guid lineupId, CancellationToken cancellationToken = default)
        => _lineupAppService.GetAsync(teamId, lineupId, cancellationToken);

    /// <summary>Creates an empty lineup in a formation from the catalog. Head coach only.</summary>
    [HttpPost]
    [Authorize(LineupPermissions.Create)]
    public Task<LineupDto> CreateAsync(Guid teamId, LineupCreateDto input, CancellationToken cancellationToken = default)
        => _lineupAppService.CreateAsync(teamId, input, cancellationToken);

    /// <summary>Replaces formation, starters, bench and captain at once. Head coach only.</summary>
    [HttpPut("{lineupId:guid}")]
    [Authorize(LineupPermissions.Update)]
    public Task<LineupDto> UpdateAsync(
        Guid teamId,
        Guid lineupId,
        LineupUpdateDto input,
        CancellationToken cancellationToken = default)
        => _lineupAppService.UpdateAsync(teamId, lineupId, input, cancellationToken);

    /// <summary>Drag and drop a player into a position; players swap when moved between slots. Head coach only.</summary>
    [HttpPut("{lineupId:guid}/slots/{slotIndex:int}")]
    [Authorize(LineupPermissions.Update)]
    public Task<LineupDto> AssignSlotAsync(
        Guid teamId,
        Guid lineupId,
        int slotIndex,
        LineupSlotUpdateDto input,
        CancellationToken cancellationToken = default)
        => _lineupAppService.AssignSlotAsync(teamId, lineupId, slotIndex, input, cancellationToken);

    /// <summary>Deletes a lineup. Head coach only.</summary>
    [HttpDelete("{lineupId:guid}")]
    [Authorize(LineupPermissions.Delete)]
    public Task DeleteAsync(Guid teamId, Guid lineupId, CancellationToken cancellationToken = default)
        => _lineupAppService.DeleteAsync(teamId, lineupId, cancellationToken);

    /// <summary>Suggests the best starting line-up for a formation from the voted skill ratings. Head coach only.</summary>
    [HttpPost("suggestions")]
    [Authorize(LineupPermissions.Suggest)]
    public Task<LineupSuggestionDto> SuggestAsync(
        Guid teamId,
        LineupSuggestionRequestDto input,
        CancellationToken cancellationToken = default)
        => _lineupAppService.SuggestAsync(teamId, input, cancellationToken);
}
