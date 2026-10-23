namespace SquadForge.Dtos.Teams;

/// <param name="DisplayName">How the creator (the head coach) appears in the squad; defaults to the profile name.</param>
public record TeamCreateDto(
    string Name,
    string? ShortName,
    string? Description,
    string? HomeGround,
    string? PrimaryColor,
    string? SecondaryColor,
    string? DisplayName,
    int? CityCode = null
) : ITeamProfileDto;
