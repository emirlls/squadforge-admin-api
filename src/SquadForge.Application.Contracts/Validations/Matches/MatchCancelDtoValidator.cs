using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Matches;

namespace SquadForge.Validations.Matches;

public class MatchCancelDtoValidator : AbstractValidator<MatchCancelDto>
{
    public MatchCancelDtoValidator()
    {
        RuleFor(x => x.Reason).MaximumLength(MatchConstants.CancellationReasonMaxLength);
    }
}
