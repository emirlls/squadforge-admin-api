namespace SquadForge.Dtos.Lookups;

/// <param name="Value">Numeric enum value used in requests.</param>
/// <param name="Name">Enum member name.</param>
/// <param name="DisplayName">Localized label for the current culture.</param>
public record LookupItemDto(int Value, string Name, string DisplayName);
