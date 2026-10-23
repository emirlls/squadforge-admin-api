using System;
using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Dtos.AttendancePolls;

/// <param name="CanRespond">Whether the current user is asked and answers are still accepted.</param>
/// <param name="Members">Every asked member with their answer; the whole team sees who comes.</param>
public record AttendancePollDto(
    Guid Id,
    Guid TeamId,
    Guid? MatchId,
    string Title,
    string? Description,
    DateTime StartsAt,
    bool IsForWholeTeam,
    bool IsCancelled,
    bool CanRespond,
    AttendanceAnswer? MyAnswer,
    AttendanceCountsDto Counts,
    IReadOnlyList<AttendanceMemberDto> Members,
    DateTime CreationTime
);
