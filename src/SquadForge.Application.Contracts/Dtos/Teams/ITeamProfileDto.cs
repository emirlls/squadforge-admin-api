namespace SquadForge.Dtos.Teams;

/// <summary>Fields shared by team create and update requests, validated by one rule set.</summary>
public interface ITeamProfileDto
{
    string Name { get; }
    string? ShortName { get; }
    string? Description { get; }
    string? HomeGround { get; }
    string? PrimaryColor { get; }
    string? SecondaryColor { get; }

    /// <summary>Province plate code; see <c>CityCatalog</c>.</summary>
    int? CityCode { get; }
}
