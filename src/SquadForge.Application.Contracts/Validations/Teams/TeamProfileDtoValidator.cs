using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Teams;

namespace SquadForge.Validations.Teams;

/// <summary>Rules shared by <see cref="TeamCreateDto"/> and <see cref="TeamUpdateDto"/>.</summary>
public class TeamProfileDtoValidator : AbstractValidator<ITeamProfileDto>
{
    public TeamProfileDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .Length(TeamConstants.NameMinLength, TeamConstants.NameMaxLength);

        RuleFor(x => x.ShortName).MaximumLength(TeamConstants.ShortNameMaxLength);
        RuleFor(x => x.Description).MaximumLength(TeamConstants.DescriptionMaxLength);
        RuleFor(x => x.HomeGround).MaximumLength(TeamConstants.HomeGroundMaxLength);

        RuleFor(x => x.PrimaryColor)
            .Matches(TeamConstants.ColorPattern)
            .When(x => !string.IsNullOrWhiteSpace(x.PrimaryColor));

        RuleFor(x => x.SecondaryColor)
            .Matches(TeamConstants.ColorPattern)
            .When(x => !string.IsNullOrWhiteSpace(x.SecondaryColor));
    }
}
