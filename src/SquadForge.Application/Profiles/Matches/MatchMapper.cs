using System;
using System.Collections.Generic;
using System.Linq;
using Riok.Mapperly.Abstractions;
using SquadForge.Dtos.Matches;
using SquadForge.Entities.Matches;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Links;
using SquadForge.Profiles.Teams;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Profiles.Matches;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MatchMapper : ITransientDependency
{
    private readonly TeamMapper _teamMapper;
    private readonly ISquadForgeLinkGenerator _linkGenerator;

    public MatchMapper(TeamMapper teamMapper, ISquadForgeLinkGenerator linkGenerator)
    {
        _teamMapper = teamMapper;
        _linkGenerator = linkGenerator;
    }

    public partial MatchParticipantDto ToDto(MatchParticipant participant);

    public partial MatchVenueDto ToDto(MatchVenue venue);

    public MatchVenue? ToVenue(MatchVenueDto? dto)
    {
        return dto is null ? null : new MatchVenue(dto.Name, dto.Address, dto.Latitude, dto.Longitude);
    }

    public MatchDto ToDto(Match match, IReadOnlyCollection<Team> teams, Guid currentUserId, DateTime now)
    {
        var homeTeam = teams.First(t => t.Id == match.HomeTeamId);
        var awayTeam = match.AwayTeamId.HasValue ? teams.FirstOrDefault(t => t.Id == match.AwayTeamId.Value) : null;

        MatchSide? mySide = homeTeam.IsMember(currentUserId)
            ? MatchSide.Home
            : awayTeam?.IsMember(currentUserId) == true ? MatchSide.Away : null;

        var invitation = match.Status == MatchStatus.AwaitingOpponent && homeTeam.IsHeadCoach(currentUserId)
            ? new MatchInvitationDto(
                match.InvitationToken,
                _linkGenerator.GetMatchInvitationLink(match.InvitationToken),
                match.InvitationExpiresAt,
                match.IsInvitationUsableAt(now))
            : null;

        var pendingResult = match.ResultProposedByTeamId.HasValue
            ? new MatchPendingResultDto(match.ProposedHomeScore!.Value, match.ProposedAwayScore!.Value, match.ResultProposedByTeamId.Value)
            : null;

        return new MatchDto(
            match.Id,
            match.Format,
            match.Status,
            _teamMapper.ToMatchTeamDto(homeTeam),
            awayTeam is null ? null : _teamMapper.ToMatchTeamDto(awayTeam),
            match.KickoffAt,
            match.DurationMinutes,
            match.Venue is null ? null : ToDto(match.Venue),
            match.Notes,
            match.HomeScore,
            match.AwayScore,
            pendingResult,
            mySide,
            homeTeam.IsHeadCoach(currentUserId) || awayTeam?.IsHeadCoach(currentUserId) == true,
            invitation,
            ToTeamSheet(match, homeTeam.Id),
            awayTeam is null ? [] : ToTeamSheet(match, awayTeam.Id),
            match.CompletedAt,
            match.CancelledAt,
            match.CancellationReason,
            match.CreationTime
        );
    }

    public MatchSummaryDto ToSummaryDto(Match match, IReadOnlyDictionary<Guid, Team> teams)
    {
        var awayTeam = match.AwayTeamId.HasValue ? teams.GetValueOrDefault(match.AwayTeamId.Value) : null;

        return new MatchSummaryDto(
            match.Id,
            match.Format,
            match.Status,
            _teamMapper.ToMatchTeamDto(teams[match.HomeTeamId]),
            awayTeam is null ? null : _teamMapper.ToMatchTeamDto(awayTeam),
            match.KickoffAt,
            match.VenueName,
            match.HomeScore,
            match.AwayScore,
            match.CreationTime
        );
    }

    public List<MatchParticipantDto> ToTeamSheet(Match match, Guid teamId)
    {
        return match.GetParticipants(teamId)
            .OrderByDescending(p => p.IsStarter)
            .ThenBy(p => p.Position ?? PlayerPosition.Striker)
            .ThenBy(p => p.ShirtNumber ?? int.MaxValue)
            .Select(ToDto)
            .ToList();
    }
}
