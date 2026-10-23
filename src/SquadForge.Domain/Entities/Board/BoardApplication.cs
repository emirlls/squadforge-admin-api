using System;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Etos.Board;
using SquadForge.Extensions;
using SquadForge.Models.Board;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace SquadForge.Entities.Board;

/// <summary>
/// A player's application to a listing. Only the listing's head coach sees it; the applicant can change or withdraw it
/// until the coach decides.
/// </summary>
public class BoardApplication : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid ListingId { get; private set; }
    public Guid TeamId { get; private set; }
    public Guid ApplicantUserId { get; private set; }

    /// <summary>The applicant's name when they applied.</summary>
    public string DisplayName { get; private set; } = default!;

    public int? Age { get; private set; }
    public PlayerPosition? Position { get; private set; }
    public string? Message { get; private set; }
    public string? ContactPhone { get; private set; }
    public bool SharesPlayerCard { get; private set; }
    public BoardApplicationStatus Status { get; private set; }
    public DateTime? DecidedAt { get; private set; }

    public bool IsPending => Status == BoardApplicationStatus.Pending;

    protected BoardApplication()
    {
    }

    internal BoardApplication(
        Guid id,
        BoardListing listing,
        Guid applicantUserId,
        string displayName,
        BoardApplicationModel model,
        Guid? tenantId = null
    ) : base(id)
    {
        TenantId = tenantId;
        ListingId = listing.Id;
        TeamId = listing.TeamId;
        ApplicantUserId = applicantUserId;
        Status = BoardApplicationStatus.Pending;
        SetDetails(displayName, model);
    }

    internal void Update(string displayName, BoardApplicationModel model)
    {
        EnsureIsPending();
        SetDetails(displayName, model);
    }

    internal void Decide(bool accepted, string listingTitle, DateTime now)
    {
        Status = accepted ? BoardApplicationStatus.Accepted : BoardApplicationStatus.Rejected;
        DecidedAt = now;

        AddDistributedEvent(new BoardApplicationDecidedEto
        {
            ListingId = ListingId,
            ApplicationId = Id,
            ApplicantUserId = ApplicantUserId,
            ListingTitle = listingTitle,
            Status = Status
        });
    }

    public void EnsureIsPending()
    {
        if (!IsPending)
        {
            throw new BusinessException(ExceptionCodes.Board.ApplicationDecided);
        }
    }

    private void SetDetails(string displayName, BoardApplicationModel model)
    {
        DisplayName = Check.NotNullOrWhiteSpace(displayName, nameof(displayName), TeamConstants.DisplayNameMaxLength).Trim();
        Age = model.Age is null
            ? null
            : Check.Range(model.Age.Value, nameof(model.Age), BoardConstants.MinAge, BoardConstants.MaxAge);
        Position = model.Position;
        Message = Check.Length(model.Message.TrimToNull(), nameof(model.Message), BoardConstants.MessageMaxLength);
        ContactPhone = Check.Length(model.ContactPhone.TrimToNull(), nameof(model.ContactPhone), BoardConstants.ContactPhoneMaxLength);
        SharesPlayerCard = model.SharesPlayerCard;

        AddDistributedEvent(new BoardApplicationSubmittedEto
        {
            ListingId = ListingId,
            TeamId = TeamId,
            ApplicationId = Id
        });
    }
}
