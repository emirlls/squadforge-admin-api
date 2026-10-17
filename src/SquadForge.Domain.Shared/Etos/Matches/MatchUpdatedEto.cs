using System;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Matches;

/// <summary>Raised when the venue, kick-off time or a team sheet of a match changes.</summary>
[EventName(EventConstants.MatchUpdated)]
public class MatchUpdatedEto
{
    public Guid MatchId { get; set; }
    public Guid HomeTeamId { get; set; }
    public Guid? AwayTeamId { get; set; }
    public Guid UpdatedByTeamId { get; set; }
}
