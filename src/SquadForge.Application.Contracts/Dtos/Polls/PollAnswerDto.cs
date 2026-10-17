using System;

namespace SquadForge.Dtos.Polls;

/// <param name="Score">1-10 for rating questions; leave empty for award picks.</param>
public record PollAnswerDto(Guid QuestionId, Guid CandidateMemberId, int? Score);
