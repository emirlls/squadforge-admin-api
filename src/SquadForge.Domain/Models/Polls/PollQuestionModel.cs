using SquadForge.Enums;

namespace SquadForge.Models.Polls;

public sealed record PollQuestionModel(
    PollQuestionType Type,
    string? Title,
    SkillAttribute? SkillAttribute,
    MatchAwardType? AwardType
);
