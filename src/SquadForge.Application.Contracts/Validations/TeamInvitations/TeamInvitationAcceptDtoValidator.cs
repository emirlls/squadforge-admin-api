using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.TeamInvitations;

namespace SquadForge.Validations.TeamInvitations;

public class TeamInvitationAcceptDtoValidator : AbstractValidator<TeamInvitationAcceptDto>
{
    public TeamInvitationAcceptDtoValidator()
    {
        RuleFor(x => x.DisplayName).MaximumLength(TeamConstants.DisplayNameMaxLength);
        RuleFor(x => x.PrimaryPosition).IsInEnum();
    }
}
