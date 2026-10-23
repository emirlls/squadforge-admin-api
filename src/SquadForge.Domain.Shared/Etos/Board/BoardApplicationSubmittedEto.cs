using System;
using SquadForge.Constants;
using Volo.Abp.EventBus;

namespace SquadForge.Etos.Board;

/// <summary>Someone applied to, or updated their application to, a team's listing. Carries no applicant details.</summary>
[EventName(EventConstants.BoardApplicationSubmitted)]
public class BoardApplicationSubmittedEto
{
    public Guid ListingId { get; set; }
    public Guid TeamId { get; set; }
    public Guid ApplicationId { get; set; }
}
