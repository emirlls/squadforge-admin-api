using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.AttendancePolls;

/// <param name="Answer">Null until the member answers.</param>
public record AttendanceMemberDto(
    Guid TeamMemberId,
    string DisplayName,
    int? ShirtNumber,
    AttendanceAnswer? Answer,
    DateTime? AnsweredAt
);
