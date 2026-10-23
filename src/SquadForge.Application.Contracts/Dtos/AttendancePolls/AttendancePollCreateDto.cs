using System;
using System.Collections.Generic;

namespace SquadForge.Dtos.AttendancePolls;

/// <param name="MatchId">An upcoming match of the team; without one the poll is for a game of the team's own.</param>
/// <param name="StartsAt">Required unless the match has a kick-off time, which is used instead.</param>
/// <param name="InviteeMemberIds">The members asked; empty or null asks the whole team, including later joiners.</param>
public record AttendancePollCreateDto(
    string Title,
    string? Description,
    Guid? MatchId,
    DateTime? StartsAt,
    IReadOnlyList<Guid>? InviteeMemberIds
);
