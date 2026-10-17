using System;
using SquadForge.Enums;

namespace SquadForge.Dtos.Polls;

/// <param name="Title">Custom title, or the localized skill / award name.</param>
public record PollQuestionDto(
    Guid Id,
    int Order,
    PollQuestionType Type,
    string Title,
    SkillAttribute? SkillAttribute,
    MatchAwardType? AwardType
);
