using System;
using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Dtos.Polls;

/// <param name="CanVote">Whether the current user may submit (or change) a ballot right now.</param>
/// <param name="MyAnswers">The current user's own ballot; other ballots are never exposed.</param>
public record PollDto(
    Guid Id,
    Guid TeamId,
    Guid? MatchId,
    PollPurpose Purpose,
    string Title,
    string? Description,
    PollStatus Status,
    DateTime ClosesAt,
    DateTime? ClosedAt,
    bool RestrictVotingToCandidates,
    int BallotCount,
    bool CanVote,
    IReadOnlyList<PollQuestionDto> Questions,
    IReadOnlyList<PollCandidateDto> Candidates,
    IReadOnlyList<PollAnswerDto> MyAnswers,
    DateTime CreationTime
);
