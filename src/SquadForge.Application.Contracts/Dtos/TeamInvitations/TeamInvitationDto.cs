using System;

namespace SquadForge.Dtos.TeamInvitations;

/// <param name="Link">Ready-to-share URL of the client app (WhatsApp, SMS ...).</param>
public record TeamInvitationDto(
    Guid Id,
    Guid TeamId,
    string Token,
    string Link,
    DateTime ExpiresAt,
    int? MaxUses,
    int UseCount,
    bool IsRevoked,
    bool IsUsable,
    DateTime CreationTime
);
