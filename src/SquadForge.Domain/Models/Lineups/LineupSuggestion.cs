using System;
using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Models.Lineups;

/// <param name="TeamMemberId"><c>null</c> when the squad has fewer available players than slots.</param>
/// <param name="Rating">The player's rating when playing this slot's position.</param>
public sealed record SuggestedSlot(int SlotIndex, PlayerPosition Position, Guid? TeamMemberId, decimal? Rating);

/// <param name="TeamStrength">Average positional rating of the starters (1-10).</param>
public sealed record LineupSuggestion(
    string FormationCode,
    IReadOnlyList<SuggestedSlot> Slots,
    IReadOnlyList<Guid> SubstituteMemberIds,
    decimal TeamStrength
);
