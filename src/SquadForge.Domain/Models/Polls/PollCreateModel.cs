using System;
using System.Collections.Generic;

namespace SquadForge.Models.Polls;

public sealed record PollCreateModel(
    string Title,
    string? Description,
    DateTime ClosesAt,
    IReadOnlyList<Guid> CandidateMemberIds,
    IReadOnlyList<PollQuestionModel> Questions,
    bool RestrictVotingToCandidates
);
