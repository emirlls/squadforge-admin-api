using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.ScorePredictions;

namespace SquadForge.Validations.ScorePredictions;

public class ScorePredictionSubmitDtoValidator : AbstractValidator<ScorePredictionSubmitDto>
{
    public ScorePredictionSubmitDtoValidator()
    {
        RuleFor(x => x.HomeScore).InclusiveBetween(0, MatchConstants.MaxScore);
        RuleFor(x => x.AwayScore).InclusiveBetween(0, MatchConstants.MaxScore);
    }
}
