using System;
using SquadForge.Constants;
using SquadForge.Enums;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Polls;

[EventName(EventConstants.PollOpened)]
public class PollOpenedEto
{
    public Guid PollId { get; set; }
    public Guid TeamId { get; set; }
    public Guid? MatchId { get; set; }
    public PollPurpose Purpose { get; set; }
    public string Title { get; set; } = default!;
    public DateTime ClosesAt { get; set; }
}
