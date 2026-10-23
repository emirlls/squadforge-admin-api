using System;
using SquadForge.Cities;
using SquadForge.Constants;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace SquadForge.Entities.PlayerProfiles;

/// <summary>
/// A player's own settings outside any team: the city they play in and whether they follow the open board there.
/// The board is matched by city, so following it requires one.
/// </summary>
public class PlayerProfile : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public int? CityCode { get; private set; }
    public bool FollowsOpenBoard { get; private set; }

    protected PlayerProfile()
    {
    }

    internal PlayerProfile(Guid id, Guid userId, Guid? tenantId = null) : base(id)
    {
        TenantId = tenantId;
        UserId = userId;
    }

    public void UpdateBoardPreferences(int? cityCode, bool followsOpenBoard)
    {
        if (followsOpenBoard && cityCode is null)
        {
            throw new BusinessException(ExceptionCodes.Board.CityRequired);
        }

        CityCode = CityCodeCheck.EnsureKnown(cityCode);
        FollowsOpenBoard = followsOpenBoard;
    }
}
