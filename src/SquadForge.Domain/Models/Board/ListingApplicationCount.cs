using System;

namespace SquadForge.Models.Board;

public record ListingApplicationCount(Guid ListingId, int Total, int Pending);
