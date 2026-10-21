using System;
using SquadForge.Constants;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace SquadForge.Entities.TeamInvitations;

/// <summary>
/// A shareable "join my team" link. The head coach sends it to friends from the pitch;
/// anyone holding a usable token can join the squad.
/// </summary>
public class TeamInvitation : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid TeamId { get; private set; }
    public string Token { get; private set; } = default!;
    public DateTime ExpiresAt { get; private set; }

    /// <summary><c>null</c> means unlimited joins until the link expires.</summary>
    public int? MaxUses { get; private set; }

    public int UseCount { get; private set; }
    public bool IsRevoked { get; private set; }

    protected TeamInvitation()
    {
    }

    internal TeamInvitation(Guid id, Guid teamId, string token, DateTime expiresAt, int? maxUses, Guid? tenantId = null)
        : base(id)
    {
        TenantId = tenantId;
        TeamId = teamId;
        Token = Check.NotNullOrWhiteSpace(token, nameof(token), TeamInvitationConstants.TokenMaxLength);
        ExpiresAt = expiresAt;
        MaxUses = maxUses;
    }

    public bool IsUsableAt(DateTime now)
    {
        return !IsRevoked && now < ExpiresAt && !IsUsageLimitReached;
    }

    public void EnsureUsableAt(DateTime now)
    {
        if (IsRevoked)
        {
            throw new BusinessException(ExceptionCodes.TeamInvitation.Revoked);
        }

        if (now >= ExpiresAt)
        {
            throw new BusinessException(ExceptionCodes.TeamInvitation.Expired);
        }

        if (IsUsageLimitReached)
        {
            throw new BusinessException(ExceptionCodes.TeamInvitation.UsageLimitReached);
        }
    }

    internal void RegisterUse(DateTime now)
    {
        EnsureUsableAt(now);
        UseCount++;
    }

    public void Revoke()
    {
        IsRevoked = true;
    }

    private bool IsUsageLimitReached => MaxUses.HasValue && UseCount >= MaxUses.Value;
}
