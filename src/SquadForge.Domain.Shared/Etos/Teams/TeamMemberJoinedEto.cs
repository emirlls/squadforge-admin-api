using System;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Teams;

[EventName(EventConstants.TeamMemberJoined)]
public class TeamMemberJoinedEto
{
    public Guid TeamId { get; set; }
    public Guid MemberId { get; set; }
    public Guid UserId { get; set; }
    public string DisplayName { get; set; } = default!;
}
