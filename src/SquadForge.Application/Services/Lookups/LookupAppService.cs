using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Cities;
using SquadForge.Dtos.Lookups;
using SquadForge.Enums;
using SquadForge.Extensions;
using SquadForge.Formations;
using SquadForge.Localization;

namespace SquadForge.Services.Lookups;

/// <summary>Static reference data (positions, skills, formations ...) with labels in the caller's language.</summary>
[AllowAnonymous]
public class LookupAppService : SquadForgeAppService, ILookupAppService
{
    private readonly IFormationCatalog _formationCatalog;
    private readonly SquadForgeEnumLocalizer _enumLocalizer;

    public LookupAppService(IFormationCatalog formationCatalog, SquadForgeEnumLocalizer enumLocalizer)
    {
        _formationCatalog = formationCatalog;
        _enumLocalizer = enumLocalizer;
    }

    public Task<SquadForgeLookupsDto> GetAsync()
    {
        var positions = Enum.GetValues<PlayerPosition>()
            .Select(p => new PositionLookupDto((int)p, p.ToString(), p.GetAbbreviation(), p.GetLine(), _enumLocalizer.Localize(p)))
            .ToList();

        return Task.FromResult(new SquadForgeLookupsDto(
            positions,
            ToLookupItems<SkillAttribute>(),
            ToLookupItems<PreferredFoot>(),
            ToLookupItems<MatchFormat>(),
            ToLookupItems<MatchAwardType>(),
            CityCatalog.All.Select(c => new CityLookupDto(c.Code, c.Name, c.Latitude, c.Longitude)).ToList()
        ));
    }

    public Task<List<FormationDto>> GetFormationsAsync(MatchFormat? format = null)
    {
        var formations = _formationCatalog.GetList(format)
            .Select(f => new FormationDto(
                f.Code,
                f.Shape,
                f.Format,
                f.Slots.Select(s => new FormationSlotDto(s.Index, s.Position, s.Position.GetAbbreviation(), s.X, s.Y)).ToList()))
            .ToList();

        return Task.FromResult(formations);
    }

    private List<LookupItemDto> ToLookupItems<TEnum>() where TEnum : struct, Enum
    {
        return Enum.GetValues<TEnum>()
            .Select(value => new LookupItemDto(Convert.ToInt32(value), value.ToString(), _enumLocalizer.Localize(value)))
            .ToList();
    }
}
