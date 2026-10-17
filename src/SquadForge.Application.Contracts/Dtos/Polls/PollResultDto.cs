using System;
using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Dtos.Polls;

public record PollResultDto(
    Guid PollId,
    string Title,
    PollPurpose Purpose,
    PollStatus Status,
    int BallotCount,
    DateTime? ClosedAt,
    IReadOnlyList<PollQuestionResultDto> Questions
);

public record PollQuestionResultDto(
    Guid QuestionId,
    string Title,
    PollQuestionType Type,
    SkillAttribute? SkillAttribute,
    MatchAwardType? AwardType,
    IReadOnlyList<PollCandidateResultDto> Candidates
);

/// <param name="AverageScore">Only for rating questions.</param>
/// <param name="IsWinner">Top of the question; ties produce co-winners.</param>
public record PollCandidateResultDto(
    Guid TeamMemberId,
    string DisplayName,
    int VoteCount,
    decimal? AverageScore,
    int Rank,
    bool IsWinner
);
