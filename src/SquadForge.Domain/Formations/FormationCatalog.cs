using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Options;
using SquadForge.Constants;
using SquadForge.Enums;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Formations;

public class FormationCatalog : IFormationCatalog, ISingletonDependency
{
    private readonly IReadOnlyDictionary<string, FormationDefinition> _formations;

    public FormationCatalog(IOptions<SquadForgeFormationOptions> options)
    {
        _formations = options.Value.Formations
            .GroupBy(f => f.Code, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Last(), StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<FormationDefinition> GetList(MatchFormat? format = null)
    {
        return _formations.Values
            .Where(f => format is null || f.Format == format)
            .OrderBy(f => f.Format)
            .ThenBy(f => f.Code, StringComparer.Ordinal)
            .ToList();
    }

    public FormationDefinition? Find(string code)
    {
        return _formations.GetValueOrDefault(code);
    }

    public FormationDefinition Get(string code)
    {
        return Find(code)
               ?? throw new BusinessException(ExceptionCodes.Lineup.FormationNotFound).WithData("Code", code);
    }
}
