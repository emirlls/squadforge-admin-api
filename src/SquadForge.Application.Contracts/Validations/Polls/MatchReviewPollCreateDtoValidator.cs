using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Polls;
using SquadForge.Enums;

namespace SquadForge.Validations.Polls;

public class MatchReviewPollCreateDtoValidator : AbstractValidator<MatchReviewPollCreateDto>
{
    public MatchReviewPollCreateDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(PollConstants.TitleMaxLength);

        RuleFor(x => x.Description).MaximumLength(PollConstants.DescriptionMaxLength);

        RuleFor(x => x.Questions)
            .NotEmpty()
            .Must(questions => questions.Count <= PollConstants.MaxQuestions)
            .WithMessage($"A poll can have at most {PollConstants.MaxQuestions} questions.");

        RuleForEach(x => x.Questions).SetValidator(new MatchReviewQuestionDtoValidator());
    }

    private sealed class MatchReviewQuestionDtoValidator : AbstractValidator<MatchReviewQuestionDto>
    {
        public MatchReviewQuestionDtoValidator()
        {
            RuleFor(x => x.Type)
                .Must(type => type is PollQuestionType.Award or PollQuestionType.PerformanceRating)
                .WithMessage("Post-match questions are either awards or performance ratings.");

            RuleFor(x => x.AwardType).IsInEnum();
            RuleFor(x => x.Title).MaximumLength(PollConstants.QuestionTitleMaxLength);

            RuleFor(x => x.Title)
                .NotEmpty()
                .When(x => x.Type == PollQuestionType.Award && (x.AwardType ?? MatchAwardType.Custom) == MatchAwardType.Custom)
                .WithMessage("Custom awards need a title.");
        }
    }
}
