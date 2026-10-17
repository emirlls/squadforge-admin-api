using System;
using Volo.Abp.Domain.Entities;

namespace SquadForge.Entities.Lineups;

/// <summary>A bench player; <see cref="Order"/> is the coach's preferred substitution order.</summary>
public class LineupSubstitute : Entity
{
    public Guid LineupId { get; private set; }
    public Guid TeamMemberId { get; private set; }
    public int Order { get; private set; }

    protected LineupSubstitute()
    {
    }

    internal LineupSubstitute(Guid lineupId, Guid teamMemberId, int order)
    {
        LineupId = lineupId;
        TeamMemberId = teamMemberId;
        Order = order;
    }

    internal void ChangeOrder(int order)
    {
        Order = order;
    }

    public override object?[] GetKeys() => [LineupId, TeamMemberId];
}
