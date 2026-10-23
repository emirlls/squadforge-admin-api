using System.Collections.Generic;

namespace SquadForge.Dtos.Lookups;

public record SquadForgeLookupsDto(
    IReadOnlyList<PositionLookupDto> Positions,
    IReadOnlyList<LookupItemDto> SkillAttributes,
    IReadOnlyList<LookupItemDto> PreferredFeet,
    IReadOnlyList<LookupItemDto> MatchFormats,
    IReadOnlyList<LookupItemDto> AwardTypes,
    IReadOnlyList<CityLookupDto> Cities
);
