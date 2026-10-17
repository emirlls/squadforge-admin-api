using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Lineups;

namespace SquadForge.Validations.Lineups;

public class LineupCreateDtoValidator : AbstractValidator<LineupCreateDto>
{
    public LineupCreateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(LineupConstants.NameMaxLength);

        RuleFor(x => x.FormationCode)
            .NotEmpty()
            .MaximumLength(LineupConstants.FormationCodeMaxLength);
    }
}
