using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Constants;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Models.PlayerCards;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Ratings;

/// <summary>
/// One card for a player across all their teams: each team's voted skills count as many times as they got votes,
/// so a team that rated the player often weighs more than one that voted once.
/// </summary>
public class PlayerCardCombiner : ITransientDependency
{
    private const int Decimals = 2;

    private readonly IPlayerRatingCalculator _ratingCalculator;

    public PlayerCardCombiner(IPlayerRatingCalculator ratingCalculator)
    {
        _ratingCalculator = ratingCalculator;
    }

    /// <param name="memberships">The player's memberships, with their skill ratings loaded.</param>
    public CombinedPlayerCard Combine(IReadOnlyCollection<TeamMember> memberships)
    {
        var skills = Enum.GetValues<SkillAttribute>().ToDictionary(
            attribute => attribute,
            attribute => CombineAttribute(memberships, attribute));
        var profile = skills.ToDictionary(skill => skill.Key, skill => skill.Value.Value);

        var rated = skills.Values.Any(skill => skill.VoteCount > 0);
        var bestPosition = _ratingCalculator.GetBestPosition(profile);
        var primaryPosition = memberships
            .Where(m => m.PrimaryPosition.HasValue)
            .OrderByDescending(m => m.SkillRatings.Sum(r => r.VoteCount))
            .ThenByDescending(m => m.JoinedAt)
            .Select(m => m.PrimaryPosition)
            .FirstOrDefault();

        return new CombinedPlayerCard(
            skills,
            _ratingCalculator.CalculateForPosition(profile, primaryPosition ?? bestPosition),
            rated ? bestPosition : null,
            primaryPosition
        );
    }

    private static SkillRatingValue CombineAttribute(IEnumerable<TeamMember> memberships, SkillAttribute attribute)
    {
        var ratings = memberships
            .SelectMany(m => m.SkillRatings)
            .Where(r => r.Attribute == attribute && r.VoteCount > 0)
            .ToList();
        var votes = ratings.Sum(r => r.VoteCount);

        return votes == 0
            ? new SkillRatingValue(SkillRatingConstants.NeutralRating, 0)
            : new SkillRatingValue(Math.Round(ratings.Sum(r => r.Value * r.VoteCount) / votes, Decimals), votes);
    }
}
