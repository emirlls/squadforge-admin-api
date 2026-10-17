using System;
using System.Collections.Generic;

namespace SquadForge.Dtos.Lineups;

/// <param name="AvailableMemberIds">Who is coming tonight; the whole squad when omitted.</param>
public record LineupSuggestionRequestDto(string FormationCode, IReadOnlyList<Guid>? AvailableMemberIds);
