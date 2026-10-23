using System;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Extensions;
using SquadForge.Models.Board;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace SquadForge.Entities.Board;

/// <summary>
/// A team's open call on the board, e.g. "Cumartesi 21:00, Kadıköy, oyuncu arıyoruz". It is shown to players who
/// follow the board in the team's city and closes at the game time (or after a fixed period without one).
/// Applications live in their own aggregate (<see cref="BoardApplication"/>) so applying never locks the listing.
/// </summary>
public class BoardListing : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid TeamId { get; private set; }

    /// <summary>The team's city when the listing was published.</summary>
    public int CityCode { get; private set; }

    public string Title { get; private set; } = default!;
    public string? Description { get; private set; }
    public string? Location { get; private set; }
    public DateTime? StartsAt { get; private set; }
    public int PlayersNeeded { get; private set; }
    public PositionLine? WantedLine { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }

    protected BoardListing()
    {
    }

    internal BoardListing(Guid id, Guid teamId, int cityCode, BoardListingModel model, DateTime now, Guid? tenantId = null)
        : base(id)
    {
        TenantId = tenantId;
        TeamId = teamId;
        CityCode = cityCode;
        Title = Check.NotNullOrWhiteSpace(model.Title, nameof(model.Title), BoardConstants.TitleMaxLength).Trim();
        Description = Check.Length(model.Description.TrimToNull(), nameof(model.Description), BoardConstants.DescriptionMaxLength);
        Location = Check.Length(model.Location.TrimToNull(), nameof(model.Location), BoardConstants.LocationMaxLength);
        StartsAt = model.StartsAt;
        PlayersNeeded = Check.Range(model.PlayersNeeded, nameof(model.PlayersNeeded), BoardConstants.MinPlayersNeeded, BoardConstants.MaxPlayersNeeded);
        WantedLine = model.WantedLine;
        ExpiresAt = model.StartsAt ?? now.AddDays(BoardConstants.DefaultValidityDays);
    }

    public bool IsOpenAt(DateTime now) => ClosedAt is null && now < ExpiresAt;

    public void EnsureOpenAt(DateTime now)
    {
        if (!IsOpenAt(now))
        {
            throw new BusinessException(ExceptionCodes.Board.ListingClosed);
        }
    }

    /// <summary>The team found its players (or gave up); closing twice changes nothing.</summary>
    public void Close(DateTime now)
    {
        ClosedAt ??= now;
    }
}
