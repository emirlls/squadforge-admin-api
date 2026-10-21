using System;

namespace SquadForge.Dtos.TeamInvitations;

/// <summary>What a friend sees after opening the link, before joining (or even registering).</summary>
public record TeamInvitationPreviewDto(
    Guid TeamId,
    string TeamName,
    string? ShortName,
    string? LogoUrl,
    string? PrimaryColor,
    int MemberCount,
    string HeadCoachName,
    DateTime ExpiresAt,
    bool IsUsable,
    bool IsAlreadyMember
);
