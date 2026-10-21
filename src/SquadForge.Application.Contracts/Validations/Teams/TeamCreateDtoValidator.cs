using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Teams;

namespace SquadForge.Validations.Teams;

public class TeamCreateDtoValidator : AbstractValidator<TeamCreateDto>
{
    public TeamCreateDtoValidator()
    {
        Include(new TeamProfileDtoValidator());

        RuleFor(x => x.DisplayName).MaximumLength(TeamConstants.DisplayNameMaxLength);
    }
}
