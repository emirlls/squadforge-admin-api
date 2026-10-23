namespace SquadForge.Dtos.Teams;

public record TeamUpdateDto(
    string Name,
    string? ShortName,
    string? Description,
    string? HomeGround,
    string? PrimaryColor,
    string? SecondaryColor,
    int? CityCode = null
) : ITeamProfileDto;
