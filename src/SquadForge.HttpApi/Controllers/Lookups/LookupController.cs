using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Dtos.Lookups;
using SquadForge.Enums;
using SquadForge.Services.Lookups;
using Volo.Abp;

namespace SquadForge.Controllers.Lookups;

[AllowAnonymous]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix + "/lookups")]
public class LookupController : SquadForgeController, ILookupAppService
{
    private readonly ILookupAppService _lookupAppService;

    public LookupController(ILookupAppService lookupAppService)
    {
        _lookupAppService = lookupAppService;
    }

    /// <summary>Positions, skills, preferred feet, match formats and award types with localized labels.</summary>
    [HttpGet]
    public Task<SquadForgeLookupsDto> GetAsync() => _lookupAppService.GetAsync();

    /// <summary>The formation catalog with pitch coordinates of every slot, optionally for one match format.</summary>
    [HttpGet("formations")]
    public Task<List<FormationDto>> GetFormationsAsync([FromQuery] MatchFormat? format = null)
        => _lookupAppService.GetFormationsAsync(format);
}
