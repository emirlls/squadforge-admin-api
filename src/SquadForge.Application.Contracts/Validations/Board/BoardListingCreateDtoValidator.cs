using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Board;

namespace SquadForge.Validations.Board;

public class BoardListingCreateDtoValidator : AbstractValidator<BoardListingCreateDto>
{
    public BoardListingCreateDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(BoardConstants.TitleMaxLength);
        RuleFor(x => x.Description).MaximumLength(BoardConstants.DescriptionMaxLength);
        RuleFor(x => x.Location).MaximumLength(BoardConstants.LocationMaxLength);
        RuleFor(x => x.PlayersNeeded).InclusiveBetween(BoardConstants.MinPlayersNeeded, BoardConstants.MaxPlayersNeeded);
        RuleFor(x => x.WantedLine).IsInEnum();
    }
}
