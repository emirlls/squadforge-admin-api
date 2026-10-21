using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Enums;

namespace SquadForge.Formations;

/// <summary>
/// Builds a <see cref="FormationDefinition"/> from its outfield lines and lays the slots out on the pitch.
/// </summary>
public static class FormationFactory
{
    private const double CentreX = 50;
    private const double GoalkeeperY = 6;
    private const double FirstLineY = 25;
    private const double LastLineY = 85;

    /// <param name="format">Players per side, goalkeeper included.</param>
    /// <param name="lines">
    /// Outfield lines ordered from defence to attack; positions inside a line are ordered left to right
    /// as the coach looks at the pitch (e.g. LB, CB, CB, RB). The goalkeeper is added automatically.
    /// </param>
    public static FormationDefinition Create(MatchFormat format, params PlayerPosition[][] lines)
    {
        if (lines.Length == 0)
        {
            throw new ArgumentException("A formation needs at least one outfield line.", nameof(lines));
        }

        var shape = string.Join("-", lines.Select(line => line.Length));
        var code = $"{(int)format}v{(int)format}-{shape}";

        var slots = new List<FormationSlotDefinition>
        {
            new(0, PlayerPosition.Goalkeeper, CentreX, GoalkeeperY)
        };

        for (var lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            var y = GetLineY(lineIndex, lines.Length);
            var line = lines[lineIndex];

            for (var i = 0; i < line.Length; i++)
            {
                var x = 100.0 * (i + 1) / (line.Length + 1);
                slots.Add(new FormationSlotDefinition(slots.Count, line[i], Math.Round(x, 1), Math.Round(y, 1)));
            }
        }

        return new FormationDefinition(code, shape, format, slots);
    }

    private static double GetLineY(int lineIndex, int lineCount)
    {
        if (lineCount == 1)
        {
            return (FirstLineY + LastLineY) / 2;
        }

        return FirstLineY + lineIndex * (LastLineY - FirstLineY) / (lineCount - 1);
    }
}
