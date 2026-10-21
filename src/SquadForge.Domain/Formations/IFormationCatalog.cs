using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Formations;

public interface IFormationCatalog
{
    IReadOnlyList<FormationDefinition> GetList(MatchFormat? format = null);

    FormationDefinition? Find(string code);

    /// <exception cref="Volo.Abp.BusinessException">When no formation has the given code.</exception>
    FormationDefinition Get(string code);
}
