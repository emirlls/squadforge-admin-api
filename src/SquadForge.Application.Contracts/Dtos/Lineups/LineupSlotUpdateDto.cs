using System;

namespace SquadForge.Dtos.Lineups;

/// <param name="TeamMemberId"><c>null</c> empties the slot.</param>
public record LineupSlotUpdateDto(Guid? TeamMemberId);
