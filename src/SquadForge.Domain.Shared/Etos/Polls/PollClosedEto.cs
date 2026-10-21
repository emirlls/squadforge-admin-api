using System;
using SquadForge.Constants;
using SquadForge.Enums;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Polls;

[EventName(EventConstants.PollClosed)]
public class PollClosedEto
{
    public Guid PollId { get; set; }
    public Guid TeamId { get; set; }
    public Guid? MatchId { get; set; }
    public PollPurpose Purpose { get; set; }

    /// <summary>Either <see cref="PollStatus.Closed"/> (results computed) or <see cref="PollStatus.Cancelled"/>.</summary>
    public PollStatus Status { get; set; }
}
