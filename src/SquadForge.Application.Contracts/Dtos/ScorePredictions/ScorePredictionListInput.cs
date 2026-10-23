using Volo.Abp.Application.Dtos;

namespace SquadForge.Dtos.ScorePredictions;

public class ScorePredictionListInput : PagedResultRequestDto
{
    /// <summary>
    /// <c>false</c>: scheduled matches and those awaiting the score confirmation, soonest first.
    /// <c>true</c>: completed matches with the points earned, latest first.
    /// </summary>
    public bool Finished { get; set; }
}
