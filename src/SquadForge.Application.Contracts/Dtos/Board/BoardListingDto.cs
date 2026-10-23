using System;
using SquadForge.Dtos.Matches;
using SquadForge.Enums;

namespace SquadForge.Dtos.Board;

/// <param name="ExpiresAt">The game time, or the end of the listing's fixed period without one.</param>
/// <param name="CanManage">The current user is the team's head coach: may close it and see the applications.</param>
/// <param name="MyApplication">The current user's application, if they applied.</param>
/// <param name="ApplicationCount">Only for the head coach; <c>null</c> for everyone else.</param>
public record BoardListingDto(
    Guid Id,
    MatchTeamDto Team,
    int CityCode,
    string Title,
    string? Description,
    string? Location,
    DateTime? StartsAt,
    int PlayersNeeded,
    PositionLine? WantedLine,
    DateTime ExpiresAt,
    bool IsOpen,
    bool CanManage,
    OwnBoardApplicationDto? MyApplication,
    int? ApplicationCount,
    int? PendingApplicationCount,
    DateTime CreationTime
);
