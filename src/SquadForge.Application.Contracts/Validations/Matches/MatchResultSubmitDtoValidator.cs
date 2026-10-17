using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Matches;

namespace SquadForge.Validations.Matches;

public class MatchResultSubmitDtoValidator : AbstractValidator<MatchResultSubmitDto>
{
    public MatchResultSubmitDtoValidator()
    {
        RuleFor(x => x.HomeScore).InclusiveBetween(0, MatchConstants.MaxScore);
        RuleFor(x => x.AwayScore).InclusiveBetween(0, MatchConstants.MaxScore);
    }
}
