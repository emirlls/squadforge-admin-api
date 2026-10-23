using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using SquadForge.Cities;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Etos.Teams;
using SquadForge.Extensions;
using SquadForge.Ratings;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace SquadForge.Entities.Teams;

/// <summary>
/// A halı saha squad. The head coach (teknik direktör) owns the team; every other member is a player.
/// Created through <see cref="Managers.Teams.TeamManager"/> because the coached-team limit spans aggregates.
/// </summary>
public class Team : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    private static readonly Regex ColorRegex = new(TeamConstants.ColorPattern, RegexOptions.Compiled);

    public Guid? TenantId { get; private set; }
    public string Name { get; private set; } = default!;
    public string? ShortName { get; private set; }
    public string? Description { get; private set; }
    public string? HomeGround { get; private set; }

    /// <summary>Province plate code (see <see cref="CityCatalog"/>); the open board shows the team's listings there.</summary>
    public int? CityCode { get; private set; }

    public string? PrimaryColor { get; private set; }
    public string? SecondaryColor { get; private set; }
    public string? LogoBlobName { get; private set; }
    public Guid HeadCoachUserId { get; private set; }

    private readonly List<TeamMember> _members = new();
    public IReadOnlyCollection<TeamMember> Members => _members.AsReadOnly();

    protected Team()
    {
    }

    internal Team(
        Guid id,
        string name,
        Guid headCoachUserId,
        Guid headCoachMemberId,
        string headCoachDisplayName,
        DateTime createdAt,
        Guid? tenantId = null
    ) : base(id)
    {
        TenantId = tenantId;
        SetName(name);
        HeadCoachUserId = headCoachUserId;
        _members.Add(new TeamMember(
            headCoachMemberId,
            id,
            headCoachUserId,
            headCoachDisplayName,
            TeamRole.HeadCoach,
            createdAt
        ));
    }

    public void UpdateProfile(
        string name,
        string? shortName,
        string? description,
        string? homeGround,
        string? primaryColor,
        string? secondaryColor,
        int? cityCode
    )
    {
        SetName(name);
        ShortName = Check.Length(shortName.TrimToNull()?.ToUpperInvariant(), nameof(shortName), TeamConstants.ShortNameMaxLength);
        Description = Check.Length(description.TrimToNull(), nameof(description), TeamConstants.DescriptionMaxLength);
        HomeGround = Check.Length(homeGround.TrimToNull(), nameof(homeGround), TeamConstants.HomeGroundMaxLength);
        CityCode = CityCodeCheck.EnsureKnown(cityCode);
        PrimaryColor = NormalizeColor(primaryColor);
        SecondaryColor = NormalizeColor(secondaryColor);
        AddTeamUpdatedEvent();
    }

    public void SetLogo(string blobName)
    {
        LogoBlobName = Check.NotNullOrWhiteSpace(blobName, nameof(blobName), TeamConstants.LogoBlobNameMaxLength);
        AddTeamUpdatedEvent();
    }

    public void RemoveLogo()
    {
        LogoBlobName = null;
        AddTeamUpdatedEvent();
    }

    internal TeamMember AddMember(Guid memberId, Guid userId, string displayName, DateTime joinedAt, int maxSquadSize)
    {
        if (IsMember(userId))
        {
            throw new BusinessException(ExceptionCodes.Team.AlreadyMember);
        }

        if (_members.Count >= maxSquadSize)
        {
            throw new BusinessException(ExceptionCodes.Team.SquadIsFull)
                .WithData("MaxSquadSize", maxSquadSize);
        }

        var member = new TeamMember(memberId, Id, userId, displayName, TeamRole.Player, joinedAt);
        _members.Add(member);

        AddDistributedEvent(new TeamMemberJoinedEto
        {
            TeamId = Id,
            MemberId = member.Id,
            UserId = userId,
            DisplayName = member.DisplayName
        });

        return member;
    }

    /// <summary>The head coach releases a player from the squad.</summary>
    public void RemoveMember(Guid memberId)
    {
        var member = GetMember(memberId);
        if (member.IsHeadCoach)
        {
            throw new BusinessException(ExceptionCodes.Team.CannotRemoveHeadCoach);
        }

        DetachMember(member, wasRemoved: true);
    }

    /// <summary>A player leaves the squad voluntarily. The head coach must hand over the role first.</summary>
    public void Leave(Guid userId)
    {
        var member = GetMemberByUserId(userId);
        if (member.IsHeadCoach)
        {
            throw new BusinessException(ExceptionCodes.Team.HeadCoachCannotLeave);
        }

        DetachMember(member, wasRemoved: false);
    }

    internal void TransferHeadCoach(Guid newHeadCoachMemberId)
    {
        var newHeadCoach = GetMember(newHeadCoachMemberId);
        if (newHeadCoach.IsHeadCoach)
        {
            throw new BusinessException(ExceptionCodes.Team.MemberAlreadyHeadCoach);
        }

        GetMemberByUserId(HeadCoachUserId).ChangeRole(TeamRole.Player);
        newHeadCoach.ChangeRole(TeamRole.HeadCoach);
        HeadCoachUserId = newHeadCoach.UserId;
        AddTeamUpdatedEvent();
    }

    public void UpdateMemberProfile(
        Guid memberId,
        string displayName,
        int? shirtNumber,
        PlayerPosition? primaryPosition,
        PlayerPosition? secondaryPosition,
        PreferredFoot? preferredFoot
    )
    {
        var member = GetMember(memberId);
        EnsureShirtNumberIsAvailable(shirtNumber, memberId);
        member.UpdateProfile(displayName, shirtNumber, primaryPosition, secondaryPosition, preferredFoot);
        AddTeamUpdatedEvent();
    }

    internal void ApplySkillRating(
        Guid memberId,
        SkillAttribute attribute,
        SkillRatingValue pollResult,
        ISkillRatingAggregationStrategy strategy,
        DateTime ratedAt
    )
    {
        GetMember(memberId).ApplySkillRating(attribute, pollResult, strategy, ratedAt);
    }

    public bool IsMember(Guid userId) => _members.Any(m => m.UserId == userId);

    public bool HasMember(Guid memberId) => _members.Any(m => m.Id == memberId);

    public bool IsHeadCoach(Guid userId) => HeadCoachUserId == userId;

    public TeamMember? FindMemberByUserId(Guid userId) => _members.FirstOrDefault(m => m.UserId == userId);

    public TeamMember GetMember(Guid memberId)
    {
        return _members.FirstOrDefault(m => m.Id == memberId)
               ?? throw new BusinessException(ExceptionCodes.Team.MemberNotFound).WithData("MemberId", memberId);
    }

    public TeamMember GetMemberByUserId(Guid userId)
    {
        return FindMemberByUserId(userId) ?? throw new BusinessException(ExceptionCodes.Team.NotMember);
    }

    public void EnsureIsMember(Guid userId)
    {
        if (!IsMember(userId))
        {
            throw new BusinessException(ExceptionCodes.Team.NotMember);
        }
    }

    public void EnsureIsHeadCoach(Guid userId)
    {
        if (!IsHeadCoach(userId))
        {
            throw new BusinessException(ExceptionCodes.Team.NotHeadCoach);
        }
    }

    private void DetachMember(TeamMember member, bool wasRemoved)
    {
        _members.Remove(member);
        AddDistributedEvent(new TeamMemberLeftEto
        {
            TeamId = Id,
            MemberId = member.Id,
            UserId = member.UserId,
            WasRemoved = wasRemoved
        });
    }

    private void EnsureShirtNumberIsAvailable(int? shirtNumber, Guid memberId)
    {
        if (shirtNumber is null)
        {
            return;
        }

        if (shirtNumber is < TeamConstants.MinShirtNumber or > TeamConstants.MaxShirtNumber)
        {
            throw new BusinessException(ExceptionCodes.Team.InvalidShirtNumber)
                .WithData("Min", TeamConstants.MinShirtNumber)
                .WithData("Max", TeamConstants.MaxShirtNumber);
        }

        if (_members.Any(m => m.Id != memberId && m.ShirtNumber == shirtNumber))
        {
            throw new BusinessException(ExceptionCodes.Team.ShirtNumberTaken)
                .WithData("ShirtNumber", shirtNumber);
        }
    }

    private void SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            TeamConstants.NameMaxLength,
            TeamConstants.NameMinLength
        ).Trim();
    }

    private static string? NormalizeColor(string? color)
    {
        var normalized = color.TrimToNull();
        if (normalized is null)
        {
            return null;
        }

        if (!ColorRegex.IsMatch(normalized))
        {
            throw new BusinessException(ExceptionCodes.Team.InvalidColor).WithData("Color", normalized);
        }

        return normalized.ToUpperInvariant();
    }

    private void AddTeamUpdatedEvent()
    {
        if (GetDistributedEvents().Any(e => e.EventData is TeamUpdatedEto))
        {
            return;
        }

        AddDistributedEvent(new TeamUpdatedEto
        {
            TeamId = Id,
            Name = Name,
            HeadCoachUserId = HeadCoachUserId
        });
    }
}
