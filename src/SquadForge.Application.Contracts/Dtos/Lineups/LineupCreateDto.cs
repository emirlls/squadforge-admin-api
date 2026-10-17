namespace SquadForge.Dtos.Lineups;

/// <param name="FormationCode">A code from the formation catalog, e.g. <c>7v7-2-3-1</c>.</param>
public record LineupCreateDto(string Name, string FormationCode);
