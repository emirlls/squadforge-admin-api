using System;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.AttendancePolls;

[EventName(EventConstants.AttendancePollOpened)]
public class AttendancePollOpenedEto
{
    public Guid PollId { get; set; }
    public Guid TeamId { get; set; }
    public Guid? MatchId { get; set; }
    public string Title { get; set; } = default!;
    public DateTime StartsAt { get; set; }
}
