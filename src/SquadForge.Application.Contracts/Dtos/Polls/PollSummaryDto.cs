using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.Polls;

public record PollSummaryDto(
    Guid Id,
    Guid TeamId,
    Guid? MatchId,
    PollPurpose Purpose,
    string Title,
    PollStatus Status,
    DateTime ClosesAt,
    DateTime? ClosedAt,
    int QuestionCount,
    int CandidateCount,
    int BallotCount,
    bool HasVoted,
    DateTime CreationTime
);
