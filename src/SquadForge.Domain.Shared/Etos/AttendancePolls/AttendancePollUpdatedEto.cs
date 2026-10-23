using System;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.AttendancePolls;

/// <summary>The poll itself changed: members were invited or it was cancelled.</summary>
[EventName(EventConstants.AttendancePollUpdated)]
public class AttendancePollUpdatedEto
{
    public Guid PollId { get; set; }
    public Guid TeamId { get; set; }
    public bool IsCancelled { get; set; }
}
