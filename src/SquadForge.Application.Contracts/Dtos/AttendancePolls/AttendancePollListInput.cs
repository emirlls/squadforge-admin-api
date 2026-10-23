using System;
using Volo.Abp.Application.Dtos;

namespace SquadForge.Dtos.AttendancePolls;

public class AttendancePollListInput : PagedResultRequestDto
{
    /// <summary><c>true</c>: games still ahead (soonest first); <c>false</c>: started or cancelled ones.</summary>
    public bool? Upcoming { get; set; }

    public Guid? MatchId { get; set; }
}
