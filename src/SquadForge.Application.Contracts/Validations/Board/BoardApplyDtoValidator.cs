using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Board;

namespace SquadForge.Validations.Board;

public class BoardApplyDtoValidator : AbstractValidator<BoardApplyDto>
{
    public BoardApplyDtoValidator()
    {
        RuleFor(x => x.Age).InclusiveBetween(BoardConstants.MinAge, BoardConstants.MaxAge);
        RuleFor(x => x.Position).IsInEnum();
        RuleFor(x => x.Message).MaximumLength(BoardConstants.MessageMaxLength);
        RuleFor(x => x.ContactPhone)
            .MaximumLength(BoardConstants.ContactPhoneMaxLength)
            .Matches(BoardConstants.ContactPhonePattern)
            .When(x => !string.IsNullOrWhiteSpace(x.ContactPhone));
    }
}
