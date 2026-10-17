using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Ratings;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace SquadForge.Entities.Teams;

/// <summary>
/// A user's membership in a team. Skill ratings are team-scoped on purpose: they are what these
/// teammates voted, so the same user can rate differently in two different halı saha groups.
/// </summary>
public class TeamMember : Entity<Guid>
{
    public Guid TeamId { get; private set; }
    public Guid UserId { get; private set; }
    public string DisplayName { get; private set; } = default!;
    public TeamRole Role { get; private set; }
    public int? ShirtNumber { get; private set; }
    public PlayerPosition? PrimaryPosition { get; private set; }
    public PlayerPosition? SecondaryPosition { get; private set; }
    public PreferredFoot? PreferredFoot { get; private set; }
    public DateTime JoinedAt { get; private set; }

    private readonly List<MemberSkillRating> _skillRatings = new();
    public IReadOnlyCollection<MemberSkillRating> SkillRatings => _skillRatings.AsReadOnly();

    public bool IsHeadCoach => Role == TeamRole.HeadCoach;

    protected TeamMember()
    {
    }

    internal TeamMember(Guid id, Guid teamId, Guid userId, string displayName, TeamRole role, DateTime joinedAt)
        : base(id)
    {
        TeamId = teamId;
        UserId = userId;
        Role = role;
        JoinedAt = joinedAt;
        SetDisplayName(displayName);
    }

    /// <summary>
    /// Every skill attribute with its current rating; attributes nobody voted on yet are neutral.
    /// </summary>
    public IReadOnlyDictionary<SkillAttribute, decimal> GetSkillProfile()
    {
        return Enum.GetValues<SkillAttribute>().ToDictionary(
            attribute => attribute,
            attribute => _skillRatings.FirstOrDefault(r => r.Attribute == attribute)?.Value
                         ?? SkillRatingConstants.NeutralRating
        );
    }

    internal void UpdateProfile(
        string displayName,
        int? shirtNumber,
        PlayerPosition? primaryPosition,
        PlayerPosition? secondaryPosition,
        PreferredFoot? preferredFoot
    )
    {
        SetDisplayName(displayName);
        ShirtNumber = shirtNumber;
        PrimaryPosition = primaryPosition;
        SecondaryPosition = secondaryPosition == primaryPosition ? null : secondaryPosition;
        PreferredFoot = preferredFoot;
    }

    internal void ChangeRole(TeamRole role)
    {
        Role = role;
    }

    internal void ApplySkillRating(
        SkillAttribute attribute,
        SkillRatingValue pollResult,
        ISkillRatingAggregationStrategy strategy,
        DateTime ratedAt
    )
    {
        var rating = _skillRatings.FirstOrDefault(r => r.Attribute == attribute);
        if (rating is null)
        {
            _skillRatings.Add(new MemberSkillRating(Id, attribute, strategy.Aggregate(null, pollResult), ratedAt));
            return;
        }

        rating.Update(strategy.Aggregate(rating.ToValue(), pollResult), ratedAt);
    }

    private void SetDisplayName(string displayName)
    {
        DisplayName = Check.NotNullOrWhiteSpace(displayName, nameof(displayName), TeamConstants.DisplayNameMaxLength)
            .Trim();
    }
}
