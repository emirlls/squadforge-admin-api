using System.Linq;
using FluentValidation;
using SquadForge.Constants;
using SquadForge.Dtos.Lineups;

namespace SquadForge.Validations.Lineups;

public class LineupUpdateDtoValidator : AbstractValidator<LineupUpdateDto>
{
    public LineupUpdateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(LineupConstants.NameMaxLength);

        RuleFor(x => x.Notes).MaximumLength(LineupConstants.NotesMaxLength);

        RuleFor(x => x.FormationCode)
            .NotEmpty()
            .MaximumLength(LineupConstants.FormationCodeMaxLength);

        RuleFor(x => x.Slots)
            .NotNull()
            .Must(slots => slots.Select(s => s.SlotIndex).Distinct().Count() == slots.Count)
            .WithMessage("Each slot index can be listed only once.");

        RuleFor(x => x.SubstituteMemberIds)
            .NotNull()
            .Must(ids => ids.Count <= LineupConstants.MaxSubstitutes)
            .WithMessage($"A lineup can have at most {LineupConstants.MaxSubstitutes} substitutes.");
    }
}
