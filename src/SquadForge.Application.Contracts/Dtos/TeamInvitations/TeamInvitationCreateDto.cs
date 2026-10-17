namespace SquadForge.Dtos.TeamInvitations;

/// <param name="ValidityHours">Defaults to the <c>SquadForge.TeamInvitation.DefaultValidityHours</c> setting.</param>
/// <param name="MaxUses">How many friends can join with this link; <c>null</c> for unlimited.</param>
public record TeamInvitationCreateDto(int? ValidityHours, int? MaxUses);
