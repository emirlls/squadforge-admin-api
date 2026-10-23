using System;
using System.Collections.Generic;

namespace SquadForge.Dtos.Teams;

public record TeamDto(
    Guid Id,
    string Name,
    string? ShortName,
    string? Description,
    string? HomeGround,
    int? CityCode,
    string? PrimaryColor,
    string? SecondaryColor,
    string? LogoUrl,
    Guid HeadCoachUserId,
    DateTime CreationTime,
    IReadOnlyList<TeamMemberDto> Members
);
