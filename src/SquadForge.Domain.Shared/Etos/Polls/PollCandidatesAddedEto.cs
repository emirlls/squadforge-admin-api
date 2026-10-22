using System;
using System.Collections.Generic;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Polls;

/// <summary>Members were added to an open poll (for example players who joined the team after it opened).</summary>
[EventName(EventConstants.PollCandidatesAdded)]
public class PollCandidatesAddedEto
{
    public Guid PollId { get; set; }
    public Guid TeamId { get; set; }
    public List<Guid> CandidateMemberIds { get; set; } = [];
}
