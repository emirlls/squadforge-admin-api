using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Teams;

namespace SquadForge.Validations.Teams;

public class TeamMemberUpdateDtoValidator : AbstractValidator<TeamMemberUpdateDto>
{
    public TeamMemberUpdateDtoValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MaximumLength(TeamConstants.DisplayNameMaxLength);

        RuleFor(x => x.ShirtNumber).InclusiveBetween(TeamConstants.MinShirtNumber, TeamConstants.MaxShirtNumber);
        RuleFor(x => x.PrimaryPosition).IsInEnum();
        RuleFor(x => x.SecondaryPosition).IsInEnum();
        RuleFor(x => x.PreferredFoot).IsInEnum();
    }
}
