using System;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Lineups;

[EventName(EventConstants.LineupChanged)]
public class LineupChangedEto
{
    public Guid TeamId { get; set; }
    public Guid LineupId { get; set; }
    public bool IsDeleted { get; set; }
}
