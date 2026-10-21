using System;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Matches;

[EventName(EventConstants.MatchScheduled)]
public class MatchScheduledEto
{
    public Guid MatchId { get; set; }
    public Guid HomeTeamId { get; set; }
    public Guid AwayTeamId { get; set; }
    public DateTime? KickoffAt { get; set; }
}
