using System;

namespace SquadForge.Dtos.Polls;

public record PollCandidateDto(Guid TeamMemberId, string DisplayName, int? ShirtNumber);
