using System;
using SquadForge.Enums;
using Volo.Abp.Application.Dtos;

namespace SquadForge.Dtos.Matches;

public class MatchListInput : PagedResultRequestDto
{
    public Guid TeamId { get; set; }
    public MatchStatus? Status { get; set; }
}
