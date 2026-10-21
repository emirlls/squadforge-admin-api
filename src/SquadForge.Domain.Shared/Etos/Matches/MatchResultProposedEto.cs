using System;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Matches;

[EventName(EventConstants.MatchResultProposed)]
public class MatchResultProposedEto
{
    public Guid MatchId { get; set; }
    public Guid HomeTeamId { get; set; }
    public Guid AwayTeamId { get; set; }
    public Guid ProposedByTeamId { get; set; }
    public int HomeScore { get; set; }
    public int AwayScore { get; set; }
}
