using System;

namespace SquadForge.Dtos.Matches;

/// <param name="Link">Ready-to-share challenge URL for the rival coach.</param>
public record MatchInvitationDto(string Token, string Link, DateTime ExpiresAt, bool IsUsable);
