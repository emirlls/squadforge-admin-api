using System;

namespace SquadForge.Dtos.Matches;

public record MatchPendingResultDto(int HomeScore, int AwayScore, Guid ProposedByTeamId);
