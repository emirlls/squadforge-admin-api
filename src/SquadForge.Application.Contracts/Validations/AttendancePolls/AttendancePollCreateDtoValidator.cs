using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.AttendancePolls;

namespace SquadForge.Validations.AttendancePolls;

public class AttendancePollCreateDtoValidator : AbstractValidator<AttendancePollCreateDto>
{
    public AttendancePollCreateDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(AttendancePollConstants.TitleMaxLength);

        RuleFor(x => x.Description).MaximumLength(AttendancePollConstants.DescriptionMaxLength);

        RuleFor(x => x.StartsAt)
            .NotNull()
            .When(x => x.MatchId is null)
            .WithMessage("A game without a match needs a start time.");

        RuleForEach(x => x.InviteeMemberIds).NotEmpty();
    }
}
