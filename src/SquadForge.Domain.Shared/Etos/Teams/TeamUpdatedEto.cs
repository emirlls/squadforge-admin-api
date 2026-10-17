using System;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Teams;

[EventName(EventConstants.TeamUpdated)]
public class TeamUpdatedEto
{
    public Guid TeamId { get; set; }
    public string Name { get; set; } = default!;
    public Guid HeadCoachUserId { get; set; }
}
