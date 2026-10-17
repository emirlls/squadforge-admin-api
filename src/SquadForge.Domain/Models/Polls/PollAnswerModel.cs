using System;

namespace SquadForge.Models.Polls;

/// <param name="QuestionId">The question being answered.</param>
/// <param name="CandidateMemberId">The chosen (award) or scored (rating) team member.</param>
/// <param name="Score">1-10 for rating questions; must be <c>null</c> for award questions.</param>
public sealed record PollAnswerModel(Guid QuestionId, Guid CandidateMemberId, int? Score);
