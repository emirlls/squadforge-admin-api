using System;

namespace SquadForge.Dtos.Matches;

public record MatchTeamDto(Guid Id, string Name, string? ShortName, string? LogoUrl, string? PrimaryColor);
