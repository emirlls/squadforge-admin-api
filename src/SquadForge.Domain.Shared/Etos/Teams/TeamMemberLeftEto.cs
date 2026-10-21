using System;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Teams;

[EventName(EventConstants.TeamMemberLeft)]
public class TeamMemberLeftEto
{
    public Guid TeamId { get; set; }
    public Guid MemberId { get; set; }
    public Guid UserId { get; set; }

    /// <summary>True when the head coach removed the member, false when the member left voluntarily.</summary>
    public bool WasRemoved { get; set; }
}
