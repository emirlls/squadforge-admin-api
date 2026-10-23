using System;
using System.Collections.Generic;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.ScorePredictions;

/// <summary>The match result is official and its predictions have earned their points.</summary>
[EventName(EventConstants.ScorePredictionsSettled)]
public class ScorePredictionsSettledEto
{
    public Guid MatchId { get; set; }
    public List<Guid> TeamIds { get; set; } = [];
}
