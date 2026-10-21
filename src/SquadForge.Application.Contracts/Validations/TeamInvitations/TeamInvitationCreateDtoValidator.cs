using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.TeamInvitations;

namespace SquadForge.Validations.TeamInvitations;

public class TeamInvitationCreateDtoValidator : AbstractValidator<TeamInvitationCreateDto>
{
    public TeamInvitationCreateDtoValidator()
    {
        RuleFor(x => x.ValidityHours)
            .InclusiveBetween(TeamInvitationConstants.MinValidityHours, TeamInvitationConstants.MaxValidityHours);

        RuleFor(x => x.MaxUses).InclusiveBetween(1, TeamInvitationConstants.MaxUsesLimit);
    }
}
