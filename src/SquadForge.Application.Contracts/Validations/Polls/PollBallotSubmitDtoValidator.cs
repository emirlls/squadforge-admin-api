using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Polls;

namespace SquadForge.Validations.Polls;

public class PollBallotSubmitDtoValidator : AbstractValidator<PollBallotSubmitDto>
{
    public PollBallotSubmitDtoValidator()
    {
        RuleFor(x => x.Answers).NotEmpty();

        RuleForEach(x => x.Answers).ChildRules(answer =>
        {
            answer.RuleFor(a => a.QuestionId).NotEmpty();
            answer.RuleFor(a => a.CandidateMemberId).NotEmpty();
            answer.RuleFor(a => a.Score).InclusiveBetween(SkillRatingConstants.MinScore, SkillRatingConstants.MaxScore);
        });
    }
}
