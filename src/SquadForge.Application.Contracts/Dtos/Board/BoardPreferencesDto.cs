namespace SquadForge.Dtos.Board;

/// <param name="CityCode">The province the player plays in; see the cities lookup.</param>
/// <param name="FollowsOpenBoard">Show the open listings of teams in that city. Requires a city.</param>
public record BoardPreferencesDto(int? CityCode, bool FollowsOpenBoard);
