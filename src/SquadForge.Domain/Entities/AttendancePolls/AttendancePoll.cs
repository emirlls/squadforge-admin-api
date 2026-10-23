using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Constants;
using SquadForge.Entities.Teams;
using SquadForge.Etos.AttendancePolls;
using SquadForge.Extensions;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace SquadForge.Entities.AttendancePolls;

/// <summary>
/// "Who is coming?" asked by the head coach before a game: a scheduled match, or a game of the team's own that
/// only has a title and a start time. Members answer yes, no or maybe until the game starts, and the whole team
/// sees who answered what. Answers live in their own aggregate (<see cref="AttendanceResponse"/>) so answering never
/// locks the poll.
/// </summary>
public class AttendancePoll : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid TeamId { get; private set; }
    public Guid? MatchId { get; private set; }
    public string Title { get; private set; } = default!;
    public string? Description { get; private set; }
    public DateTime StartsAt { get; private set; }

    /// <summary>
    /// Asks every member at the time of answering, so players who join later are included. Otherwise only the
    /// <see cref="Invitees"/> are asked.
    /// </summary>
    public bool IsForWholeTeam { get; private set; }

    public DateTime? CancelledAt { get; private set; }

    private readonly List<AttendanceInvitee> _invitees = new();
    public IReadOnlyCollection<AttendanceInvitee> Invitees => _invitees.AsReadOnly();

    public bool IsCancelled => CancelledAt.HasValue;

    protected AttendancePoll()
    {
    }

    internal AttendancePoll(
        Guid id,
        Guid teamId,
        Guid? matchId,
        string title,
        string? description,
        DateTime startsAt,
        IReadOnlyCollection<Guid> inviteeMemberIds,
        Guid? tenantId = null
    ) : base(id)
    {
        TenantId = tenantId;
        TeamId = teamId;
        MatchId = matchId;
        Title = Check.NotNullOrWhiteSpace(title, nameof(title), AttendancePollConstants.TitleMaxLength).Trim();
        Description = Check.Length(description.TrimToNull(), nameof(description), AttendancePollConstants.DescriptionMaxLength);
        StartsAt = startsAt;
        IsForWholeTeam = inviteeMemberIds.Count == 0;
        _invitees.AddRange(inviteeMemberIds.Distinct().Select(memberId => new AttendanceInvitee(Id, memberId)));

        AddDistributedEvent(new AttendancePollOpenedEto
        {
            PollId = Id,
            TeamId = TeamId,
            MatchId = MatchId,
            Title = Title,
            StartsAt = StartsAt
        });
    }

    public bool IsInvited(Guid memberId) => IsForWholeTeam || _invitees.Any(i => i.TeamMemberId == memberId);

    /// <summary>The current members who are asked; former members drop out.</summary>
    public IReadOnlyList<TeamMember> GetAudience(Team team) => team.Members.Where(m => IsInvited(m.Id)).ToList();

    public bool AcceptsResponsesAt(DateTime now) => !IsCancelled && now < StartsAt;

    public void EnsureAcceptsResponsesAt(DateTime now)
    {
        if (!AcceptsResponsesAt(now))
        {
            throw new BusinessException(ExceptionCodes.AttendancePoll.ResponsesClosed);
        }
    }

    public void EnsureIsInvited(Guid memberId)
    {
        if (!IsInvited(memberId))
        {
            throw new BusinessException(ExceptionCodes.AttendancePoll.NotInvited);
        }
    }

    /// <summary>
    /// Asks more members while answers are still accepted, e.g. players who joined after the poll was opened.
    /// A poll for the whole team already includes everyone, so nothing changes there.
    /// </summary>
    /// <returns>The members that were actually added.</returns>
    internal IReadOnlyList<Guid> AddInvitees(IEnumerable<Guid> memberIds, DateTime now)
    {
        EnsureAcceptsResponsesAt(now);
        if (IsForWholeTeam)
        {
            return [];
        }

        var added = memberIds.Distinct().Where(memberId => !IsInvited(memberId)).ToList();
        if (added.Count == 0)
        {
            return added;
        }

        _invitees.AddRange(added.Select(memberId => new AttendanceInvitee(Id, memberId)));
        AddUpdatedEvent();
        return added;
    }

    /// <summary>The game is off. Only possible before it starts; answers are kept but no longer accepted.</summary>
    public void Cancel(DateTime now)
    {
        EnsureAcceptsResponsesAt(now);

        CancelledAt = now;
        AddUpdatedEvent();
    }

    /// <summary>Follows the linked match when its kick-off time moves.</summary>
    internal void Reschedule(DateTime startsAt)
    {
        if (IsCancelled || startsAt == StartsAt)
        {
            return;
        }

        StartsAt = startsAt;
        AddUpdatedEvent();
    }

    private void AddUpdatedEvent()
    {
        AddDistributedEvent(new AttendancePollUpdatedEto
        {
            PollId = Id,
            TeamId = TeamId,
            IsCancelled = IsCancelled
        });
    }
}
