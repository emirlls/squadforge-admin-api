using System.Collections.Generic;

namespace SquadForge.Dtos.Lineups;

public record LineupSuggestionDto(
    string FormationCode,
    decimal TeamStrength,
    IReadOnlyList<LineupSlotDto> Slots,
    IReadOnlyList<LineupSubstituteDto> Substitutes
);
