using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Matches;

namespace SquadForge.Validations.Matches;

public class MatchDetailsUpdateDtoValidator : AbstractValidator<MatchDetailsUpdateDto>
{
    public MatchDetailsUpdateDtoValidator()
    {
        RuleFor(x => x.DurationMinutes).InclusiveBetween(MatchConstants.MinDurationMinutes, MatchConstants.MaxDurationMinutes);
        RuleFor(x => x.Notes).MaximumLength(MatchConstants.NotesMaxLength);
        RuleFor(x => x.Venue!).SetValidator(new MatchVenueDtoValidator()).When(x => x.Venue is not null);
    }
}
