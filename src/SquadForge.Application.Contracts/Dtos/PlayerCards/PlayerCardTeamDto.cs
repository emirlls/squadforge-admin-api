using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.PlayerCards;

/// <param name="OverallRating">The player's rating in this team alone.</param>
/// <param name="VoteCount">Skill votes the player got in this team.</param>
public record PlayerCardTeamDto(
    Guid TeamId,
    string Name,
    string? ShortName,
    string? LogoUrl,
    string? PrimaryColor,
    TeamRole Role,
    int? ShirtNumber,
    decimal OverallRating,
    int VoteCount
);
