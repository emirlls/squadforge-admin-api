using System;

namespace SquadForge.Models.Polls;

/// <summary>Raw, database-aggregated votes of one candidate on one question.</summary>
public sealed record PollAnswerTally(Guid QuestionId, Guid CandidateMemberId, int VoteCount, int ScoreSum);
