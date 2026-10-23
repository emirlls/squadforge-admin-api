using System;
using SquadForge.Constants;
using SquadForge.Enums;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Board;

/// <summary>The head coach accepted or rejected an application; only the applicant is told.</summary>
[EventName(EventConstants.BoardApplicationDecided)]
public class BoardApplicationDecidedEto
{
    public Guid ListingId { get; set; }
    public Guid ApplicationId { get; set; }
    public Guid ApplicantUserId { get; set; }
    public string ListingTitle { get; set; } = default!;
    public BoardApplicationStatus Status { get; set; }
}
