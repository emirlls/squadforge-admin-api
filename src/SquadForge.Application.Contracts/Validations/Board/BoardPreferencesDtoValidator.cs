using FluentValidation;
using SquadForge.Cities;
using SquadForge.Dtos.Board;

namespace SquadForge.Validations.Board;

public class BoardPreferencesDtoValidator : AbstractValidator<BoardPreferencesDto>
{
    public BoardPreferencesDtoValidator()
    {
        RuleFor(x => x.CityCode)
            .Must(code => CityCatalog.Exists(code!.Value))
            .When(x => x.CityCode.HasValue);

        // The board is matched by city, so following it without one would show nothing.
        RuleFor(x => x.CityCode)
            .NotNull()
            .When(x => x.FollowsOpenBoard);
    }
}
