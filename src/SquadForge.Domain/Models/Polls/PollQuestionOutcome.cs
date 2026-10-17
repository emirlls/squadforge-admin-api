using System;

namespace SquadForge.Models.Polls;

/// <param name="AverageScore">Only for rating questions.</param>
/// <param name="Rank">Dense rank inside the question, 1 = best.</param>
/// <param name="IsWinner">Top of the question; ties produce co-winners.</param>
public sealed record PollQuestionOutcome(
    Guid QuestionId,
    Guid CandidateMemberId,
    int VoteCount,
    decimal? AverageScore,
    int Rank,
    bool IsWinner
);
