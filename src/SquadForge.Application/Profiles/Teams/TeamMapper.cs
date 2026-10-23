using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Constants;
using SquadForge.Dtos.Matches;
using SquadForge.Dtos.Teams;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Links;
using SquadForge.Ratings;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Profiles.Teams;

public class TeamMapper : ITransientDependency
{
    private readonly IPlayerRatingCalculator _ratingCalculator;
    private readonly ISquadForgeLinkGenerator _linkGenerator;

    public TeamMapper(IPlayerRatingCalculator ratingCalculator, ISquadForgeLinkGenerator linkGenerator)
    {
        _ratingCalculator = ratingCalculator;
        _linkGenerator = linkGenerator;
    }

    /// <param name="photoUrls">Profile photo URLs by user id (see <see cref="IProfilePhotoUrlProvider"/>).</param>
    public TeamDto ToDto(Team team, IReadOnlyDictionary<Guid, string> photoUrls)
    {
        var members = team.Members
            .OrderByDescending(m => m.IsHeadCoach)
            .ThenBy(m => m.ShirtNumber ?? int.MaxValue)
            .ThenBy(m => m.DisplayName, StringComparer.CurrentCulture)
            .Select(member => ToMemberDto(member, photoUrls.GetValueOrDefault(member.UserId)))
            .ToList();

        return new TeamDto(
            team.Id,
            team.Name,
            team.ShortName,
            team.Description,
            team.HomeGround,
            team.CityCode,
            team.PrimaryColor,
            team.SecondaryColor,
            _linkGenerator.GetTeamLogoUrl(team),
            team.HeadCoachUserId,
            team.CreationTime,
            members
        );
    }

    public TeamMemberDto ToMemberDto(TeamMember member, string? photoUrl)
    {
        return new TeamMemberDto(
            member.Id,
            member.UserId,
            member.DisplayName,
            member.Role,
            member.ShirtNumber,
            member.PrimaryPosition,
            member.SecondaryPosition,
            member.PreferredFoot,
            member.JoinedAt,
            _ratingCalculator.CalculateOverall(member),
            member.SkillRatings.Count == 0 ? null : _ratingCalculator.GetBestPosition(member.GetSkillProfile()),
            ToSkillRatingDtos(member),
            photoUrl
        );
    }

    public TeamSummaryDto ToSummaryDto(Team team, Guid? currentUserId)
    {
        return new TeamSummaryDto(
            team.Id,
            team.Name,
            team.ShortName,
            team.PrimaryColor,
            team.SecondaryColor,
            _linkGenerator.GetTeamLogoUrl(team),
            team.Members.Count,
            team.HeadCoachUserId,
            currentUserId.HasValue ? team.FindMemberByUserId(currentUserId.Value)?.Role : null,
            team.CityCode
        );
    }

    public MatchTeamDto ToMatchTeamDto(Team team)
    {
        return new MatchTeamDto(team.Id, team.Name, team.ShortName, _linkGenerator.GetTeamLogoUrl(team), team.PrimaryColor);
    }

    private static List<SkillRatingDto> ToSkillRatingDtos(TeamMember member)
    {
        return Enum.GetValues<SkillAttribute>()
            .Select(attribute =>
            {
                var rating = member.SkillRatings.FirstOrDefault(r => r.Attribute == attribute);
                return new SkillRatingDto(
                    attribute,
                    rating?.Value ?? SkillRatingConstants.NeutralRating,
                    rating?.VoteCount ?? 0
                );
            })
            .ToList();
    }
}
