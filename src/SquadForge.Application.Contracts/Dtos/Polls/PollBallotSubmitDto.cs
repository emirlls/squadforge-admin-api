using System.Collections.Generic;

namespace SquadForge.Dtos.Polls;

/// <summary>The voter's complete ballot; submitting again replaces the previous answers.</summary>
public record PollBallotSubmitDto(IReadOnlyList<PollAnswerDto> Answers);
