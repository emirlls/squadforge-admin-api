using System;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.ScorePredictions;

/// <summary>A member predicted or changed their prediction. Teammates see predictions right away.</summary>
[EventName(EventConstants.ScorePredictionSubmitted)]
public class ScorePredictionSubmittedEto
{
    public Guid MatchId { get; set; }
    public Guid TeamId { get; set; }
    public Guid TeamMemberId { get; set; }
    public int HomeScore { get; set; }
    public int AwayScore { get; set; }
}
