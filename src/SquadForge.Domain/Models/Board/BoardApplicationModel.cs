using SquadForge.Enums;

namespace SquadForge.Models.Board;

/// <summary>What an applicant chooses to tell the head coach; everything is optional.</summary>
/// <param name="ContactPhone">Shared with the listing's head coach only.</param>
/// <param name="SharesPlayerCard">Whether the head coach may see the applicant's overall player card.</param>
public record BoardApplicationModel(
    int? Age,
    PlayerPosition? Position,
    string? Message,
    string? ContactPhone,
    bool SharesPlayerCard
);
