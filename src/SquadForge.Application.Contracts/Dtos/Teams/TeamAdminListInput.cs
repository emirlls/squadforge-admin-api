using Volo.Abp.Application.Dtos;

namespace SquadForge.Dtos.Teams;

public class TeamAdminListInput : PagedResultRequestDto
{
    /// <summary>Case-insensitive search in team name and short name.</summary>
    public string? Filter { get; set; }
}
