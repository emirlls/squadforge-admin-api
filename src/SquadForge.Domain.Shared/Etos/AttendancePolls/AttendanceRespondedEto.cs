using System;
using SquadForge.Constants;
using SquadForge.Enums;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.AttendancePolls;

/// <summary>A member answered or changed their answer. Attendance is not anonymous: the team sees who comes.</summary>
[EventName(EventConstants.AttendanceResponded)]
public class AttendanceRespondedEto
{
    public Guid PollId { get; set; }
    public Guid TeamId { get; set; }
    public Guid TeamMemberId { get; set; }
    public AttendanceAnswer Answer { get; set; }
}
