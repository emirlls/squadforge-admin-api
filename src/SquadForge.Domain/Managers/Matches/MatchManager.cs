using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Entities.Lineups;
using SquadForge.Entities.Matches;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Models.Matches;
using SquadForge.Repositories.Teams;
using SquadForge.Security;
using SquadForge.Settings;
using Volo.Abp;
using Volo.Abp.Domain.Services;
using Volo.Abp.Settings;

namespace SquadForge.Managers.Matches;

public class MatchManager : DomainService
{
    private readonly ITeamRepository _teamRepository;
    private readonly IInvitationTokenGenerator _tokenGenerator;
    private readonly ISettingProvider _settingProvider;

    public MatchManager(
        ITeamRepository teamRepository,
        IInvitationTokenGenerator tokenGenerator,
        ISettingProvider settingProvider
    )
    {
        _teamRepository = teamRepository;
        _tokenGenerator = tokenGenerator;
        _settingProvider = settingProvider;
    }

    public async Task<Match> CreateAsync(
        Team homeTeam,
        Guid requestedByUserId,
        MatchFormat format,
        DateTime? kickoffAt,
        int? durationMinutes,
        MatchVenue? venue,
        string? notes,
        int? invitationValidityHours
    )
    {
        homeTeam.EnsureIsHeadCoach(requestedByUserId);

        var validityHours = await GetInvitationValidityHoursAsync(invitationValidityHours);
        var match = new Match(
            GuidGenerator.Create(),
            homeTeam.Id,
            format,
            _tokenGenerator.Generate(),
            Clock.Now.AddHours(validityHours),
            homeTeam.TenantId
        );
        match.InitializeDetails(kickoffAt, durationMinutes, venue, notes, Clock.Now);

        return match;
    }

    public async Task RenewInvitationAsync(Match match, Team homeTeam, Guid requestedByUserId, int? validityHours)
    {
        if (match.HomeTeamId != homeTeam.Id)
        {
            throw new BusinessException(ExceptionCodes.Match.NotParticipantCoach);
        }

        homeTeam.EnsureIsHeadCoach(requestedByUserId);
        var hours = await GetInvitationValidityHoursAsync(validityHours);
        match.RenewInvitation(_tokenGenerator.Generate(), Clock.Now.AddHours(hours));
    }

    /// <summary>The rival coach accepts the challenge link on behalf of a team they coach.</summary>
    public async Task AcceptInvitationAsync(
        Match match,
        Team awayTeam,
        Guid requestedByUserId,
        CancellationToken cancellationToken = default
    )
    {
        awayTeam.EnsureIsHeadCoach(requestedByUserId);

        if (awayTeam.Id == match.HomeTeamId)
        {
            throw new BusinessException(ExceptionCodes.Match.CannotPlayAgainstItself);
        }

        var homeTeam = await _teamRepository.GetAsync(match.HomeTeamId, includeDetails: false, cancellationToken);
        if (homeTeam.HeadCoachUserId == requestedByUserId)
        {
            throw new BusinessException(ExceptionCodes.Match.SameCoachForBothTeams);
        }

        match.AcceptInvitation(awayTeam.Id, Clock.Now);
    }

    /// <summary>
    /// Submits a complete lineup as the team sheet. Nobody may appear on both sheets: a player can only
    /// play for one side, even if they are a member of both teams.
    /// </summary>
    public void SubmitTeamSheet(Match match, Team team, Lineup lineup, Guid requestedByUserId)
    {
        team.EnsureIsHeadCoach(requestedByUserId);

        if (!match.IsParticipant(team.Id))
        {
            throw new BusinessException(ExceptionCodes.Match.NotParticipantCoach);
        }

        if (lineup.TeamId != team.Id)
        {
            throw new BusinessException(ExceptionCodes.Match.LineupBelongsToAnotherTeam);
        }

        if (lineup.Format != match.Format)
        {
            throw new BusinessException(ExceptionCodes.Lineup.FormatMismatch)
                .WithData("LineupFormat", lineup.Format)
                .WithData("MatchFormat", match.Format);
        }

        if (!lineup.IsComplete)
        {
            throw new BusinessException(ExceptionCodes.Lineup.IncompleteLineup);
        }

        var players = BuildTeamSheet(team, lineup);
        var opponentUserIds = match.Participants
            .Where(p => p.TeamId != team.Id)
            .Select(p => p.UserId)
            .ToHashSet();

        if (players.Any(p => opponentUserIds.Contains(p.UserId)))
        {
            throw new BusinessException(ExceptionCodes.Match.PlayerInBothTeams);
        }

        match.SubmitTeamSheet(team.Id, lineup.Id, players);
    }

    /// <summary>The participating team the user coaches; coach-only match actions are taken on its behalf.</summary>
    public async Task<Team> GetActingTeamAsync(
        Match match,
        Guid userId,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    )
    {
        var teams = await _teamRepository.GetListByIdsAsync(GetTeamIds(match), includeDetails, cancellationToken);
        return teams.FirstOrDefault(t => t.IsHeadCoach(userId))
               ?? throw new BusinessException(ExceptionCodes.Match.NotParticipantCoach);
    }

    public async Task EnsureCanViewAsync(Match match, Guid userId, CancellationToken cancellationToken = default)
    {
        foreach (var teamId in GetTeamIds(match))
        {
            if (await _teamRepository.IsMemberAsync(teamId, userId, cancellationToken))
            {
                return;
            }
        }

        throw new BusinessException(ExceptionCodes.Match.NotParticipantMember);
    }

    private static List<MatchParticipantModel> BuildTeamSheet(Team team, Lineup lineup)
    {
        var starters = lineup.Slots.Select(slot =>
        {
            var member = team.GetMember(slot.TeamMemberId!.Value);
            return ToParticipant(member, slot.Position, isStarter: true, lineup.CaptainMemberId == member.Id);
        });

        var substitutes = lineup.Substitutes.Select(substitute =>
            ToParticipant(team.GetMember(substitute.TeamMemberId), position: null, isStarter: false, isCaptain: false));

        return starters.Concat(substitutes).ToList();
    }

    private static MatchParticipantModel ToParticipant(TeamMember member, PlayerPosition? position, bool isStarter, bool isCaptain)
    {
        return new MatchParticipantModel(
            member.Id,
            member.UserId,
            member.DisplayName,
            member.ShirtNumber,
            position,
            isStarter,
            isCaptain
        );
    }

    private static IEnumerable<Guid> GetTeamIds(Match match)
    {
        yield return match.HomeTeamId;
        if (match.AwayTeamId.HasValue)
        {
            yield return match.AwayTeamId.Value;
        }
    }

    private async Task<int> GetInvitationValidityHoursAsync(int? requestedHours)
    {
        var hours = requestedHours
                    ?? await _settingProvider.GetAsync<int>(SquadForgeSettings.MatchInvitationValidityHours);
        if (hours is < MatchConstants.MinInvitationValidityHours or > MatchConstants.MaxInvitationValidityHours)
        {
            throw new BusinessException(ExceptionCodes.Match.InvalidInvitationValidity)
                .WithData("Min", MatchConstants.MinInvitationValidityHours)
                .WithData("Max", MatchConstants.MaxInvitationValidityHours);
        }

        return hours;
    }
}
