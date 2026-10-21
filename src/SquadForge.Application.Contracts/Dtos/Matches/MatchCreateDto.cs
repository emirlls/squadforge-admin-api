using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.Matches;

/// <param name="TeamId">The team you coach; it becomes the home side.</param>
/// <param name="KickoffAt">Optional; either coach can set it later.</param>
/// <param name="Venue">Optional; either coach can set it later.</param>
/// <param name="InvitationValidityHours">Defaults to the <c>SquadForge.Match.InvitationValidityHours</c> setting.</param>
public record MatchCreateDto(
    Guid TeamId,
    MatchFormat Format,
    DateTime? KickoffAt,
    int? DurationMinutes,
    MatchVenueDto? Venue,
    string? Notes,
    int? InvitationValidityHours
);
