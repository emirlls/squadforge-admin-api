using System;
using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Dtos.Polls;

/// <param name="CandidateMemberIds">The players whose skills will be rated.</param>
/// <param name="Attributes">Skills to rate (pace, passing ...); all skills when omitted.</param>
/// <param name="RestrictVotingToCandidates">Only the rated players vote on each other when true.</param>
public record SkillAssessmentPollCreateDto(
    string Title,
    string? Description,
    DateTime ClosesAt,
    IReadOnlyList<Guid> CandidateMemberIds,
    IReadOnlyList<SkillAttribute>? Attributes,
    bool RestrictVotingToCandidates = false
);
