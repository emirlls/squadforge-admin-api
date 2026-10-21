using SquadForge.Enums;

namespace SquadForge.Dtos.Lookups;

public record PositionLookupDto(int Value, string Name, string Code, PositionLine Line, string DisplayName);
