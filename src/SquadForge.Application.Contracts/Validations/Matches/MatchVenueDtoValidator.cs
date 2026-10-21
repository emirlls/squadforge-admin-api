using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Matches;

namespace SquadForge.Validations.Matches;

public class MatchVenueDtoValidator : AbstractValidator<MatchVenueDto>
{
    public MatchVenueDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(MatchConstants.VenueNameMaxLength);

        RuleFor(x => x.Address).MaximumLength(MatchConstants.VenueAddressMaxLength);
        RuleFor(x => x.Latitude).InclusiveBetween(-90d, 90d);
        RuleFor(x => x.Longitude).InclusiveBetween(-180d, 180d);

        RuleFor(x => x)
            .Must(venue => venue.Latitude.HasValue == venue.Longitude.HasValue)
            .WithMessage("Latitude and longitude must be given together.");
    }
}
