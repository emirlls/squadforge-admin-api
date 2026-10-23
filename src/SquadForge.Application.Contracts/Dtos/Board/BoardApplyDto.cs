using SquadForge.Enums;

namespace SquadForge.Dtos.Board;

/// <summary>Everything is optional; applying again updates the application until the head coach decides.</summary>
/// <param name="ContactPhone">Shared with the listing's head coach only.</param>
/// <param name="SharesPlayerCard">Let the head coach see the applicant's overall player card.</param>
public record BoardApplyDto(
    int? Age,
    PlayerPosition? Position,
    string? Message,
    string? ContactPhone,
    bool SharesPlayerCard
);
