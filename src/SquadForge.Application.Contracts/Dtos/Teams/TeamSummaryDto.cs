using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.Teams;

/// <param name="MyRole">The current user's role in the team; <c>null</c> in admin listings.</param>
public record TeamSummaryDto(
    Guid Id,
    string Name,
    string? ShortName,
    string? PrimaryColor,
    string? SecondaryColor,
    string? LogoUrl,
    int MemberCount,
    Guid HeadCoachUserId,
    TeamRole? MyRole,
    int? CityCode
);
