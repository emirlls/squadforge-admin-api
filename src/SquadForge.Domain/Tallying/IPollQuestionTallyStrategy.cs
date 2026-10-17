using System.Collections.Generic;
using SquadForge.Entities.Polls;
using SquadForge.Enums;
using SquadForge.Models.Polls;

namespace SquadForge.Tallying;

/// <summary>Turns the raw votes of one question into ranked outcomes. One strategy per question type.</summary>
public interface IPollQuestionTallyStrategy
{
    bool CanTally(PollQuestionType questionType);

    IReadOnlyList<PollQuestionOutcome> Tally(PollQuestion question, IReadOnlyCollection<PollAnswerTally> tallies);
}
