using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Polls;

namespace SquadForge.Validations.Polls;

public class PollCandidatesAddDtoValidator : AbstractValidator<PollCandidatesAddDto>
{
    public PollCandidatesAddDtoValidator()
    {
        RuleFor(x => x.MemberIds).NotEmpty();
        RuleFor(x => x.MemberIds.Count).LessThanOrEqualTo(TeamConstants.DefaultMaxSquadSize).When(x => x.MemberIds is not null);
        RuleForEach(x => x.MemberIds).NotEmpty();
    }
}
