using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Etos.Lineups;
using SquadForge.Extensions;
using SquadForge.Formations;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace SquadForge.Entities.Lineups;

/// <summary>
/// A tactical sheet prepared by the head coach: a formation, who starts where, the bench and the captain.
/// A team can keep several (plan A, plan B ...) and submit one as the team sheet of a match.
/// Operations that take member ids are internal: <see cref="Managers.Lineups.LineupManager"/> first
/// checks that the members belong to the team.
/// </summary>
public class Lineup : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid TeamId { get; private set; }
    public string Name { get; private set; } = default!;
    public string FormationCode { get; private set; } = default!;
    public MatchFormat Format { get; private set; }
    public Guid? CaptainMemberId { get; private set; }
    public string? Notes { get; private set; }

    private readonly List<LineupSlot> _slots = new();
    public IReadOnlyCollection<LineupSlot> Slots => _slots.OrderBy(s => s.SlotIndex).ToList().AsReadOnly();

    private readonly List<LineupSubstitute> _substitutes = new();
    public IReadOnlyCollection<LineupSubstitute> Substitutes => _substitutes.OrderBy(s => s.Order).ToList().AsReadOnly();

    /// <summary>True when every starting position has a player.</summary>
    public bool IsComplete => _slots.All(s => !s.IsEmpty);

    protected Lineup()
    {
    }

    internal Lineup(Guid id, Guid teamId, string name, FormationDefinition formation, Guid? tenantId = null)
        : base(id)
    {
        TenantId = tenantId;
        TeamId = teamId;
        SetName(name);
        ApplyFormation(formation);
    }

    public void UpdateDetails(string name, string? notes)
    {
        SetName(name);
        Notes = Check.Length(notes.TrimToNull(), nameof(notes), LineupConstants.NotesMaxLength);
        AddChangedEvent();
    }

    /// <summary>
    /// Switches to another shape. Starters keep their place when the new shape has the same position,
    /// then a position on the same line; whoever does not fit moves to the bench.
    /// </summary>
    public void ChangeFormation(FormationDefinition formation)
    {
        if (string.Equals(formation.Code, FormationCode, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var starters = _slots
            .Where(s => !s.IsEmpty)
            .OrderBy(s => s.SlotIndex)
            .Select(s => new Starter(s.Position, s.TeamMemberId!.Value))
            .ToList();

        ApplyFormation(formation);
        MoveToBench(PlaceStarters(starters));
        DropCaptainIfNotStarting();
        AddChangedEvent();
    }

    /// <summary>Replaces the whole sheet: slots missing from <paramref name="slotAssignments"/> are emptied.</summary>
    internal void Arrange(
        IReadOnlyDictionary<int, Guid?> slotAssignments,
        IReadOnlyList<Guid> substituteMemberIds,
        Guid? captainMemberId
    )
    {
        foreach (var slotIndex in slotAssignments.Keys)
        {
            GetSlot(slotIndex);
        }

        var starterIds = slotAssignments.Values.Where(id => id.HasValue).Select(id => id!.Value);
        EnsureNoDuplicatePlayers(starterIds.Concat(substituteMemberIds));

        foreach (var slot in _slots)
        {
            if (slotAssignments.TryGetValue(slot.SlotIndex, out var memberId) && memberId.HasValue)
            {
                slot.Assign(memberId.Value);
            }
            else
            {
                slot.Clear();
            }
        }

        ReplaceSubstitutes(substituteMemberIds);
        SetCaptain(captainMemberId);
        AddChangedEvent();
    }

    /// <summary>
    /// Drag and drop: puts the member into the slot. A player moved from another slot swaps places with
    /// the current occupant; otherwise the occupant goes to the bench.
    /// </summary>
    internal void AssignPlayer(int slotIndex, Guid memberId)
    {
        var target = GetSlot(slotIndex);
        if (target.TeamMemberId == memberId)
        {
            return;
        }

        var displacedMemberId = target.TeamMemberId;
        var sourceSlot = _slots.FirstOrDefault(s => s.TeamMemberId == memberId);

        target.Assign(memberId);

        if (sourceSlot is not null)
        {
            if (displacedMemberId.HasValue)
            {
                sourceSlot.Assign(displacedMemberId.Value);
            }
            else
            {
                sourceSlot.Clear();
            }
        }
        else
        {
            _substitutes.RemoveAll(s => s.TeamMemberId == memberId);
            if (displacedMemberId.HasValue)
            {
                MoveToBench([displacedMemberId.Value]);
            }

            NormalizeBenchOrder();
        }

        DropCaptainIfNotStarting();
        AddChangedEvent();
    }

    public void ClearSlot(int slotIndex)
    {
        var slot = GetSlot(slotIndex);
        slot.Clear();
        DropCaptainIfNotStarting();
        AddChangedEvent();
    }

    public void SetCaptain(Guid? memberId)
    {
        if (memberId.HasValue && !IsStarter(memberId.Value))
        {
            throw new BusinessException(ExceptionCodes.Lineup.CaptainMustBeStarter);
        }

        CaptainMemberId = memberId;
        AddChangedEvent();
    }

    /// <summary>Takes a member who left the team out of the sheet.</summary>
    public void RemovePlayer(Guid memberId)
    {
        var changed = false;
        foreach (var slot in _slots.Where(s => s.TeamMemberId == memberId))
        {
            slot.Clear();
            changed = true;
        }

        if (_substitutes.RemoveAll(s => s.TeamMemberId == memberId) > 0)
        {
            NormalizeBenchOrder();
            changed = true;
        }

        if (!changed)
        {
            return;
        }

        DropCaptainIfNotStarting();
        AddChangedEvent();
    }

    public bool IsStarter(Guid memberId) => _slots.Any(s => s.TeamMemberId == memberId);

    public bool Contains(Guid memberId) => IsStarter(memberId) || _substitutes.Any(s => s.TeamMemberId == memberId);

    public LineupSlot GetSlot(int slotIndex)
    {
        return _slots.FirstOrDefault(s => s.SlotIndex == slotIndex)
               ?? throw new BusinessException(ExceptionCodes.Lineup.SlotNotFound).WithData("SlotIndex", slotIndex);
    }

    /// <summary>Starters in slot order followed by the bench in substitution order.</summary>
    public IReadOnlyList<Guid> GetMemberIds()
    {
        return Slots.Where(s => !s.IsEmpty).Select(s => s.TeamMemberId!.Value)
            .Concat(Substitutes.Select(s => s.TeamMemberId))
            .ToList();
    }

    private void ApplyFormation(FormationDefinition formation)
    {
        foreach (var definition in formation.Slots)
        {
            var slot = _slots.FirstOrDefault(s => s.SlotIndex == definition.Index);
            if (slot is null)
            {
                _slots.Add(new LineupSlot(Id, definition.Index, definition.Position, definition.X, definition.Y));
                continue;
            }

            slot.Reshape(definition.Position, definition.X, definition.Y);
            slot.Clear();
        }

        var validIndexes = formation.Slots.Select(s => s.Index).ToHashSet();
        _slots.RemoveAll(s => !validIndexes.Contains(s.SlotIndex));

        FormationCode = formation.Code;
        Format = formation.Format;
    }

    private List<Guid> PlaceStarters(IReadOnlyList<Starter> starters)
    {
        var unplaced = starters.ToList();
        Func<PlayerPosition, PlayerPosition, bool>[] fitRules =
        [
            (slotPosition, playerPosition) => slotPosition == playerPosition,
            (slotPosition, playerPosition) => slotPosition.GetLine() == playerPosition.GetLine()
        ];

        foreach (var fits in fitRules)
        {
            foreach (var starter in unplaced.ToList())
            {
                var slot = _slots
                    .OrderBy(s => s.SlotIndex)
                    .FirstOrDefault(s => s.IsEmpty && fits(s.Position, starter.Position));
                if (slot is null)
                {
                    continue;
                }

                slot.Assign(starter.MemberId);
                unplaced.Remove(starter);
            }
        }

        return unplaced.Select(s => s.MemberId).ToList();
    }

    /// <summary>When the bench is already full the player simply drops out of this sheet; they stay in the team.</summary>
    private void MoveToBench(IEnumerable<Guid> memberIds)
    {
        foreach (var memberId in memberIds)
        {
            if (_substitutes.Count >= LineupConstants.MaxSubstitutes || _substitutes.Any(s => s.TeamMemberId == memberId))
            {
                continue;
            }

            var nextOrder = _substitutes.Count == 0 ? 1 : _substitutes.Max(s => s.Order) + 1;
            _substitutes.Add(new LineupSubstitute(Id, memberId, nextOrder));
        }
    }

    private void ReplaceSubstitutes(IReadOnlyList<Guid> memberIds)
    {
        if (memberIds.Count > LineupConstants.MaxSubstitutes)
        {
            throw new BusinessException(ExceptionCodes.Lineup.TooManySubstitutes)
                .WithData("Max", LineupConstants.MaxSubstitutes);
        }

        _substitutes.RemoveAll(s => !memberIds.Contains(s.TeamMemberId));
        for (var i = 0; i < memberIds.Count; i++)
        {
            var existing = _substitutes.FirstOrDefault(s => s.TeamMemberId == memberIds[i]);
            if (existing is null)
            {
                _substitutes.Add(new LineupSubstitute(Id, memberIds[i], i + 1));
            }
            else
            {
                existing.ChangeOrder(i + 1);
            }
        }
    }

    private void NormalizeBenchOrder()
    {
        var order = 1;
        foreach (var substitute in _substitutes.OrderBy(s => s.Order))
        {
            substitute.ChangeOrder(order++);
        }
    }

    private void DropCaptainIfNotStarting()
    {
        if (CaptainMemberId.HasValue && !IsStarter(CaptainMemberId.Value))
        {
            CaptainMemberId = null;
        }
    }

    private static void EnsureNoDuplicatePlayers(IEnumerable<Guid> memberIds)
    {
        var duplicate = memberIds.GroupBy(id => id).FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
        {
            throw new BusinessException(ExceptionCodes.Lineup.DuplicatePlayer).WithData("MemberId", duplicate.Key);
        }
    }

    private void SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), LineupConstants.NameMaxLength).Trim();
    }

    private void AddChangedEvent()
    {
        if (GetDistributedEvents().Any(e => e.EventData is LineupChangedEto))
        {
            return;
        }

        AddDistributedEvent(new LineupChangedEto { TeamId = TeamId, LineupId = Id });
    }

    private sealed record Starter(PlayerPosition Position, Guid MemberId);
}
