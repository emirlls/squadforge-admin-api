using System.Collections.Generic;
using System.Threading.Tasks;
using SquadForge.Dtos.Lookups;
using SquadForge.Enums;
using Volo.Abp.Application.Services;

namespace SquadForge.Services.Lookups;

public interface ILookupAppService : IApplicationService
{
    Task<SquadForgeLookupsDto> GetAsync();

    Task<List<FormationDto>> GetFormationsAsync(MatchFormat? format = null);
}
