using System;

namespace SquadForge.Dtos.Matches;

/// <param name="LineupId">A complete lineup of your team in the match's format.</param>
public record MatchTeamSheetSubmitDto(Guid LineupId);
