using System;
using System.Collections.Generic;

namespace SquadForge.Dtos.Polls;

/// <param name="CandidateMemberIds">Defaults to the players on the submitted team sheet.</param>
/// <param name="RestrictVotingToCandidates">By default only the players who played can vote.</param>
public record MatchReviewPollCreateDto(
    string Title,
    string? Description,
    DateTime ClosesAt,
    IReadOnlyList<MatchReviewQuestionDto> Questions,
    IReadOnlyList<Guid>? CandidateMemberIds,
    bool RestrictVotingToCandidates = true
);
