using System;
using System.Collections.Generic;

namespace SquadForge.Dtos.AttendancePolls;

/// <param name="MemberIds">Team members to ask as well; those already asked are skipped.</param>
public record AttendanceInviteesAddDto(IReadOnlyList<Guid> MemberIds);
