using System;
using Volo.Abp.Domain.Entities;

namespace SquadForge.Entities.Polls;

public class PollCandidate : Entity
{
    public Guid PollId { get; private set; }
    public Guid TeamMemberId { get; private set; }

    protected PollCandidate()
    {
    }

    internal PollCandidate(Guid pollId, Guid teamMemberId)
    {
        PollId = pollId;
        TeamMemberId = teamMemberId;
    }

    public override object?[] GetKeys() => [PollId, TeamMemberId];
}
