using System;

namespace SquadForge.Dtos.Lineups;

public record LineupSlotAssignmentDto(int SlotIndex, Guid? TeamMemberId);
