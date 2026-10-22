using System;
using System.Collections.Generic;

namespace SquadForge.Dtos.Polls;

/// <param name="MemberIds">Team members to add as candidates; those already in the poll are skipped.</param>
public record PollCandidatesAddDto(IReadOnlyList<Guid> MemberIds);
