using System;
using System.Collections.Generic;

namespace SquadForge.Dtos.Lineups;

/// <summary>Full replacement of a lineup; slots that are not listed are emptied.</summary>
public record LineupUpdateDto(
    string Name,
    string? Notes,
    string FormationCode,
    IReadOnlyList<LineupSlotAssignmentDto> Slots,
    IReadOnlyList<Guid> SubstituteMemberIds,
    Guid? CaptainMemberId
);
