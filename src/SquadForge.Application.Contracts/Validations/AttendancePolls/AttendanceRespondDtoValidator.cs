using FluentValidation;
using SquadForge.Dtos.AttendancePolls;

namespace SquadForge.Validations.AttendancePolls;

public class AttendanceRespondDtoValidator : AbstractValidator<AttendanceRespondDto>
{
    public AttendanceRespondDtoValidator()
    {
        RuleFor(x => x.Answer).IsInEnum();
    }
}
