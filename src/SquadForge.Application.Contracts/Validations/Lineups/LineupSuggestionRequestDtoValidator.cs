using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Lineups;

namespace SquadForge.Validations.Lineups;

public class LineupSuggestionRequestDtoValidator : AbstractValidator<LineupSuggestionRequestDto>
{
    public LineupSuggestionRequestDtoValidator()
    {
        RuleFor(x => x.FormationCode)
            .NotEmpty()
            .MaximumLength(LineupConstants.FormationCodeMaxLength);
    }
}
