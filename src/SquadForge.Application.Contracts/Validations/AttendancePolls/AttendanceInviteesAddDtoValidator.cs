using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.AttendancePolls;

namespace SquadForge.Validations.AttendancePolls;

public class AttendanceInviteesAddDtoValidator : AbstractValidator<AttendanceInviteesAddDto>
{
    public AttendanceInviteesAddDtoValidator()
    {
        RuleFor(x => x.MemberIds).NotEmpty();
        RuleFor(x => x.MemberIds.Count).LessThanOrEqualTo(TeamConstants.DefaultMaxSquadSize).When(x => x.MemberIds is not null);
        RuleForEach(x => x.MemberIds).NotEmpty();
    }
}
