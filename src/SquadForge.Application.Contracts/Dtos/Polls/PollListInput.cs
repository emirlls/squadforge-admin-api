using System;
using SquadForge.Enums;
using Volo.Abp.Application.Dtos;

namespace SquadForge.Dtos.Polls;

public class PollListInput : PagedResultRequestDto
{
    public PollStatus? Status { get; set; }
    public PollPurpose? Purpose { get; set; }
    public Guid? MatchId { get; set; }
}
