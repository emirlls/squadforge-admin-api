using System;
using SquadForge.Enums;
using Volo.Abp.Domain.Entities;

namespace SquadForge.Entities.Lineups;

/// <summary>A place in the starting eleven, copied from the formation so history survives catalog changes.</summary>
public class LineupSlot : Entity
{
    public Guid LineupId { get; private set; }
    public int SlotIndex { get; private set; }
    public PlayerPosition Position { get; private set; }
    public double X { get; private set; }
    public double Y { get; private set; }
    public Guid? TeamMemberId { get; private set; }

    public bool IsEmpty => TeamMemberId is null;

    protected LineupSlot()
    {
    }

    internal LineupSlot(Guid lineupId, int slotIndex, PlayerPosition position, double x, double y)
    {
        LineupId = lineupId;
        SlotIndex = slotIndex;
        Reshape(position, x, y);
    }

    internal void Reshape(PlayerPosition position, double x, double y)
    {
        Position = position;
        X = x;
        Y = y;
    }

    internal void Assign(Guid teamMemberId)
    {
        TeamMemberId = teamMemberId;
    }

    internal void Clear()
    {
        TeamMemberId = null;
    }

    public override object?[] GetKeys() => [LineupId, SlotIndex];
}
