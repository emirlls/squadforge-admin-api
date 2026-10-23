using System;
using Volo.Abp.Domain.Entities;

namespace SquadForge.Entities.AttendancePolls;

/// <summary>A member asked by an attendance poll that is not addressed to the whole team.</summary>
public class AttendanceInvitee : Entity
{
    public Guid PollId { get; private set; }
    public Guid TeamMemberId { get; private set; }

    protected AttendanceInvitee()
    {
    }

    internal AttendanceInvitee(Guid pollId, Guid teamMemberId)
    {
        PollId = pollId;
        TeamMemberId = teamMemberId;
    }

    public override object?[] GetKeys() => [PollId, TeamMemberId];
}
