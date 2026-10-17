using System.Collections.Generic;

namespace SquadForge.Formations;

/// <summary>
/// Extension point for the formation catalog. A formation registered later with the same code replaces the earlier one.
/// </summary>
public class SquadForgeFormationOptions
{
    public List<FormationDefinition> Formations { get; } = new();
}
