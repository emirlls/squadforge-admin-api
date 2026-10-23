using System;
using System.Collections.Generic;

namespace SquadForge.Models.AttendancePolls;

/// <param name="StartsAt">When the game starts; ignored for a match with a kick-off time, which is used instead.</param>
/// <param name="InviteeMemberIds">The members asked; empty asks the whole team, including players who join later.</param>
public sealed record AttendancePollCreateModel(
    string Title,
    string? Description,
    DateTime? StartsAt,
    IReadOnlyList<Guid> InviteeMemberIds
);
