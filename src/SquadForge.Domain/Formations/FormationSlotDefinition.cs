using SquadForge.Enums;

namespace SquadForge.Formations;

/// <param name="Index">Zero-based slot index; 0 is always the goalkeeper.</param>
/// <param name="Position">The position the slot asks for.</param>
/// <param name="X">Horizontal pitch coordinate, 0 (left touchline) to 100 (right touchline).</param>
/// <param name="Y">Vertical pitch coordinate, 0 (own goal line) to 100 (opponent goal line).</param>
public sealed record FormationSlotDefinition(int Index, PlayerPosition Position, double X, double Y);
