using System.Linq;
using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Polls;

namespace SquadForge.Validations.Polls;

public class SkillAssessmentPollCreateDtoValidator : AbstractValidator<SkillAssessmentPollCreateDto>
{
    public SkillAssessmentPollCreateDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(PollConstants.TitleMaxLength);

        RuleFor(x => x.Description).MaximumLength(PollConstants.DescriptionMaxLength);

        RuleFor(x => x.CandidateMemberIds).NotEmpty();

        RuleForEach(x => x.Attributes).IsInEnum();

        RuleFor(x => x.Attributes)
            .Must(attributes => attributes!.Distinct().Count() == attributes!.Count)
            .When(x => x.Attributes is not null)
            .WithMessage("Each skill can be listed only once.");
    }
}
