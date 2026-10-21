namespace SquadForge.Dtos.Matches;

/// <param name="Name">Halı saha name, e.g. "Yıldız Halı Saha - 2 Nolu Saha".</param>
public record MatchVenueDto(string Name, string? Address, double? Latitude, double? Longitude);
