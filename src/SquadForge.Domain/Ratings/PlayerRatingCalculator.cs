using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Constants;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Ratings;

public class PlayerRatingCalculator : IPlayerRatingCalculator, ITransientDependency
{
    private const int Decimals = 2;

    private readonly IPositionRatingWeightProvider _weightProvider;

    public PlayerRatingCalculator(IPositionRatingWeightProvider weightProvider)
    {
        _weightProvider = weightProvider;
    }

    public decimal CalculateForPosition(IReadOnlyDictionary<SkillAttribute, decimal> skills, PlayerPosition position)
    {
        var rating = _weightProvider.GetWeights(position)
            .Sum(weight => weight.Value * skills.GetValueOrDefault(weight.Key, SkillRatingConstants.NeutralRating));

        return Math.Round(rating, Decimals);
    }

    public decimal CalculateOverall(TeamMember member)
    {
        var skills = member.GetSkillProfile();
        var position = member.PrimaryPosition ?? GetBestPosition(skills);
        return CalculateForPosition(skills, position);
    }

    public PlayerPosition GetBestPosition(IReadOnlyDictionary<SkillAttribute, decimal> skills)
    {
        return Enum.GetValues<PlayerPosition>()
            .OrderByDescending(position => CalculateForPosition(skills, position))
            .ThenBy(position => position)
            .First();
    }
}
