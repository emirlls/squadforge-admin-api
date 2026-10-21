using System;
using SquadForge.Enums;
using SquadForge.Ratings;
using Volo.Abp.Domain.Entities;

namespace SquadForge.Entities.Teams;

public class MemberSkillRating : Entity
{
    public Guid TeamMemberId { get; private set; }
    public SkillAttribute Attribute { get; private set; }
    public decimal Value { get; private set; }
    public int VoteCount { get; private set; }
    public DateTime LastRatedAt { get; private set; }

    protected MemberSkillRating()
    {
    }

    internal MemberSkillRating(Guid teamMemberId, SkillAttribute attribute, SkillRatingValue rating, DateTime ratedAt)
    {
        TeamMemberId = teamMemberId;
        Attribute = attribute;
        Update(rating, ratedAt);
    }

    internal void Update(SkillRatingValue rating, DateTime ratedAt)
    {
        Value = rating.Value;
        VoteCount = rating.VoteCount;
        LastRatedAt = ratedAt;
    }

    public SkillRatingValue ToValue() => new(Value, VoteCount);

    public override object?[] GetKeys() => [TeamMemberId, Attribute];
}
