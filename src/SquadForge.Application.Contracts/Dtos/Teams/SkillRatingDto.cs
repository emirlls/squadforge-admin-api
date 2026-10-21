using SquadForge.Enums;

namespace SquadForge.Dtos.Teams;

/// <param name="VoteCount">0 means nobody has voted yet and <paramref name="Value"/> is the neutral default.</param>
public record SkillRatingDto(SkillAttribute Attribute, decimal Value, int VoteCount);
