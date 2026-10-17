using SquadForge.Enums;

namespace SquadForge.Dtos.Teams;

public record TeamMemberUpdateDto(
    string DisplayName,
    int? ShirtNumber,
    PlayerPosition? PrimaryPosition,
    PlayerPosition? SecondaryPosition,
    PreferredFoot? PreferredFoot
);
