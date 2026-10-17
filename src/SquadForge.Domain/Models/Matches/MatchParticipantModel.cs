using System;
using SquadForge.Enums;

namespace SquadForge.Models.Matches;

public sealed record MatchParticipantModel(
    Guid TeamMemberId,
    Guid UserId,
    string DisplayName,
    int? ShirtNumber,
    PlayerPosition? Position,
    bool IsStarter,
    bool IsCaptain
);
