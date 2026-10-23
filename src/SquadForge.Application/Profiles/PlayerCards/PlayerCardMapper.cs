using System.Collections.Generic;
using System.Linq;
using SquadForge.Dtos.PlayerCards;
using SquadForge.Dtos.Teams;
using SquadForge.Entities.Teams;
using SquadForge.Links;
using SquadForge.Models.PlayerCards;
using SquadForge.Ratings;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Profiles.PlayerCards;

public class PlayerCardMapper : ITransientDependency
{
    private readonly IPlayerRatingCalculator _ratingCalculator;
    private readonly ISquadForgeLinkGenerator _linkGenerator;

    public PlayerCardMapper(IPlayerRatingCalculator ratingCalculator, ISquadForgeLinkGenerator linkGenerator)
    {
        _ratingCalculator = ratingCalculator;
        _linkGenerator = linkGenerator;
    }

    public PlayerCardDto ToDto(
        CombinedPlayerCard card,
        string displayName,
        string? photoUrl,
        IReadOnlyList<PlayerCardTeamDto> teams)
    {
        return new PlayerCardDto(
            displayName,
            photoUrl,
            card.OverallRating,
            card.BestPosition,
            card.PrimaryPosition,
            card.Skills
                .OrderBy(skill => skill.Key)
                .Select(skill => new SkillRatingDto(skill.Key, skill.Value.Value, skill.Value.VoteCount))
                .ToList(),
            teams
        );
    }

    public PlayerCardTeamDto ToTeamDto(Team team, TeamMember member)
    {
        return new PlayerCardTeamDto(
            team.Id,
            team.Name,
            team.ShortName,
            _linkGenerator.GetTeamLogoUrl(team),
            team.PrimaryColor,
            member.Role,
            member.ShirtNumber,
            _ratingCalculator.CalculateOverall(member),
            member.SkillRatings.Sum(r => r.VoteCount)
        );
    }
}
