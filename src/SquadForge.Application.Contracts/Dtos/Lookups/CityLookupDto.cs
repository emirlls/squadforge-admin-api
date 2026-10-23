namespace SquadForge.Dtos.Lookups;

/// <param name="Code">Province plate code, used in requests.</param>
/// <param name="Latitude">Approximate city centre, for opening maps there.</param>
public record CityLookupDto(int Code, string Name, double Latitude, double Longitude);
