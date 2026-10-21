using System;

namespace SquadForge.Dtos.Matches;

/// <summary>Full replacement of when and where the match is played.</summary>
public record MatchDetailsUpdateDto(
    DateTime? KickoffAt,
    int? DurationMinutes,
    MatchVenueDto? Venue,
    string? Notes
);
