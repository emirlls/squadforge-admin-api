using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Matches;

namespace SquadForge.Validations.Matches;

public class MatchCreateDtoValidator : AbstractValidator<MatchCreateDto>
{
    public MatchCreateDtoValidator()
    {
        RuleFor(x => x.TeamId).NotEmpty();
        RuleFor(x => x.Format).IsInEnum();
        RuleFor(x => x.DurationMinutes).InclusiveBetween(MatchConstants.MinDurationMinutes, MatchConstants.MaxDurationMinutes);
        RuleFor(x => x.Notes).MaximumLength(MatchConstants.NotesMaxLength);
        RuleFor(x => x.Venue!).SetValidator(new MatchVenueDtoValidator()).When(x => x.Venue is not null);

        RuleFor(x => x.InvitationValidityHours)
            .InclusiveBetween(MatchConstants.MinInvitationValidityHours, MatchConstants.MaxInvitationValidityHours);
    }
}
