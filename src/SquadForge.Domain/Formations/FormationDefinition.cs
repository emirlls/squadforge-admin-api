using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Enums;
using SquadForge.Extensions;
using Volo.Abp;

namespace SquadForge.Formations;

/// <summary>
/// An immutable tactical shape such as 7v7 "2-3-1" or 11v11 "4-2-3-1", including the goalkeeper slot.
/// </summary>
public sealed class FormationDefinition
{
    public string Code { get; }
    public string Shape { get; }
    public MatchFormat Format { get; }
    public IReadOnlyList<FormationSlotDefinition> Slots { get; }

    public FormationDefinition(string code, string shape, MatchFormat format, IReadOnlyList<FormationSlotDefinition> slots)
    {
        Code = Check.NotNullOrWhiteSpace(code, nameof(code));
        Shape = Check.NotNullOrWhiteSpace(shape, nameof(shape));
        Format = format;
        Slots = Check.NotNull(slots, nameof(slots));

        if (slots.Count != format.GetPlayersOnPitch())
        {
            throw new ArgumentException(
                $"Formation '{code}' has {slots.Count} slots but {format} needs {format.GetPlayersOnPitch()}.",
                nameof(slots));
        }

        if (slots.Count(s => s.Position == PlayerPosition.Goalkeeper) != 1)
        {
            throw new ArgumentException($"Formation '{code}' must have exactly one goalkeeper slot.", nameof(slots));
        }

        if (slots.Select(s => s.Index).Distinct().Count() != slots.Count)
        {
            throw new ArgumentException($"Formation '{code}' has duplicate slot indexes.", nameof(slots));
        }
    }
}
