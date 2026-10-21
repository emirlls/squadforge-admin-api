using System;

namespace SquadForge.Dtos.Matches;

/// <param name="TeamId">The team you coach that takes the challenge as the away side.</param>
public record MatchInvitationAcceptDto(Guid TeamId);
