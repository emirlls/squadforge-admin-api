using FluentValidation;
using SquadForge.Dtos.Teams;

namespace SquadForge.Validations.Teams;

public class TeamUpdateDtoValidator : AbstractValidator<TeamUpdateDto>
{
    public TeamUpdateDtoValidator()
    {
        Include(new TeamProfileDtoValidator());
    }
}
