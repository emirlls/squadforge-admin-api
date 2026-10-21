using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Constants;
using SquadForge.Entities.Lineups;
using SquadForge.Entities.Teams;
using SquadForge.Formations;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Services;

namespace SquadForge.Managers.Lineups;

public class LineupManager : DomainService
{
    private readonly IFormationCatalog _formationCatalog;

    public LineupManager(IFormationCatalog formationCatalog)
    {
        _formationCatalog = formationCatalog;
    }

    public Lineup Create(Team team, Guid requestedByUserId, string name, string formationCode)
    {
        team.EnsureIsHeadCoach(requestedByUserId);
        return new Lineup(GuidGenerator.Create(), team.Id, name, _formationCatalog.Get(formationCode), team.TenantId);
    }

    public void EnsureCanManage(Lineup lineup, Team team, Guid userId)
    {
        EnsureBelongsTo(lineup, team);
        team.EnsureIsHeadCoach(userId);
    }

    public void ChangeFormation(Lineup lineup, string formationCode)
    {
        lineup.ChangeFormation(_formationCatalog.Get(formationCode));
    }

    public void Arrange(
        Lineup lineup,
        Team team,
        IReadOnlyDictionary<int, Guid?> slotAssignments,
        IReadOnlyList<Guid> substituteMemberIds,
        Guid? captainMemberId
    )
    {
        EnsureBelongsTo(lineup, team);
        EnsureMembersBelongTo(team, slotAssignments.Values.Where(id => id.HasValue).Select(id => id!.Value));
        EnsureMembersBelongTo(team, substituteMemberIds);
        lineup.Arrange(slotAssignments, substituteMemberIds, captainMemberId);
    }

    /// <param name="memberId"><c>null</c> empties the slot.</param>
    public void AssignPlayer(Lineup lineup, Team team, int slotIndex, Guid? memberId)
    {
        EnsureBelongsTo(lineup, team);

        if (memberId is null)
        {
            lineup.ClearSlot(slotIndex);
            return;
        }

        EnsureMembersBelongTo(team, [memberId.Value]);
        lineup.AssignPlayer(slotIndex, memberId.Value);
    }

    private static void EnsureBelongsTo(Lineup lineup, Team team)
    {
        if (lineup.TeamId != team.Id)
        {
            throw new EntityNotFoundException(typeof(Lineup), lineup.Id);
        }
    }

    private static void EnsureMembersBelongTo(Team team, IEnumerable<Guid> memberIds)
    {
        foreach (var memberId in memberIds)
        {
            if (!team.HasMember(memberId))
            {
                throw new BusinessException(ExceptionCodes.Lineup.MemberNotInTeam).WithData("MemberId", memberId);
            }
        }
    }
}
