using System;
using SquadForge.Enums;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace SquadForge.Entities.AttendancePolls;

/// <summary>One member's answer to an attendance poll. Members can change it until the game starts.</summary>
public class AttendanceResponse : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid PollId { get; private set; }
    public Guid TeamMemberId { get; private set; }
    public Guid UserId { get; private set; }
    public AttendanceAnswer Answer { get; private set; }

    protected AttendanceResponse()
    {
    }

    internal AttendanceResponse(
        Guid id,
        Guid pollId,
        Guid teamMemberId,
        Guid userId,
        AttendanceAnswer answer,
        Guid? tenantId = null
    ) : base(id)
    {
        TenantId = tenantId;
        PollId = pollId;
        TeamMemberId = teamMemberId;
        UserId = userId;
        Answer = answer;
    }

    internal void ChangeAnswer(AttendanceAnswer answer)
    {
        Answer = answer;
    }
}
