using System;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Matches;

[EventName(EventConstants.MatchCancelled)]
public class MatchCancelledEto
{
    public Guid MatchId { get; set; }
    public Guid HomeTeamId { get; set; }
    public Guid? AwayTeamId { get; set; }
    public Guid CancelledByTeamId { get; set; }
    public string? Reason { get; set; }
}
