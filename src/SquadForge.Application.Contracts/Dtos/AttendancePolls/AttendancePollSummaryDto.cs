using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.AttendancePolls;

public record AttendancePollSummaryDto(
    Guid Id,
    Guid TeamId,
    Guid? MatchId,
    string Title,
    DateTime StartsAt,
    bool IsCancelled,
    bool CanRespond,
    AttendanceAnswer? MyAnswer,
    AttendanceCountsDto Counts,
    DateTime CreationTime
);
