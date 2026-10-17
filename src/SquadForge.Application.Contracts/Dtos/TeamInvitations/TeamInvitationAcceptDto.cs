using SquadForge.Enums;

namespace SquadForge.Dtos.TeamInvitations;

/// <param name="DisplayName">Name shown in the squad; defaults to the profile name.</param>
/// <param name="PrimaryPosition">"Where do you play?" - helps the coach build the lineup.</param>
public record TeamInvitationAcceptDto(string? DisplayName, PlayerPosition? PrimaryPosition);
