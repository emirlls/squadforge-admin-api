using System;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Polls;

/// <summary>Carries only the turnout, never who voted for whom: ballots are anonymous.</summary>
[EventName(EventConstants.PollBallotSubmitted)]
public class PollBallotSubmittedEto
{
    public Guid PollId { get; set; }
    public Guid TeamId { get; set; }
    public int BallotCount { get; set; }
}
