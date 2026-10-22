using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Constants;
using SquadForge.Dtos.Matches;
using SquadForge.Entities.Matches;
using SquadForge.Entities.Teams;
using SquadForge.Managers.Matches;
using SquadForge.Permissions.Matches;
using SquadForge.Profiles.Matches;
using SquadForge.Profiles.Teams;
using SquadForge.Repositories.Lineups;
using SquadForge.Repositories.Matches;
using SquadForge.Repositories.Teams;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;
using Volo.Abp.Users;

namespace SquadForge.Services.Matches;

[Authorize]
public class MatchAppService : SquadForgeAppService, IMatchAppService
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMatchRepository _matchRepository;
    private readonly ILineupRepository _lineupRepository;
    private readonly MatchManager _matchManager;
    private readonly MatchMapper _matchMapper;
    private readonly TeamMapper _teamMapper;

    public MatchAppService(
        ITeamRepository teamRepository,
        IMatchRepository matchRepository,
        ILineupRepository lineupRepository,
        MatchManager matchManager,
        MatchMapper matchMapper,
        TeamMapper teamMapper
    )
    {
        _teamRepository = teamRepository;
        _matchRepository = matchRepository;
        _lineupRepository = lineupRepository;
        _matchManager = matchManager;
        _matchMapper = matchMapper;
        _teamMapper = teamMapper;
    }

    [Authorize(MatchPermissions.Create)]
    public async Task<MatchDto> CreateAsync(MatchCreateDto input, CancellationToken cancellationToken = default)
    {
        var homeTeam = await _teamRepository.GetAsync(input.TeamId, includeDetails: false, cancellationToken);
        await EnsureActiveMatchLimitAsync(homeTeam.Id, cancellationToken);

        var match = await _matchManager.CreateAsync(
            homeTeam,
            CurrentUser.GetId(),
            input.Format,
            input.KickoffAt,
            input.DurationMinutes,
            _matchMapper.ToVenue(input.Venue),
            input.Notes,
            input.InvitationValidityHours
        );

        await _matchRepository.InsertAsync(match, autoSave: true, cancellationToken);
        return await BuildDtoAsync(match, cancellationToken);
    }

    [Authorize(MatchPermissions.Default)]
    public async Task<MatchInvitationPreviewDto> GetInvitationPreviewAsync(
        string token,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var match = await FindByInvitationTokenAsync(token, cancellationToken);
        var homeTeam = await _teamRepository.GetAsync(match.HomeTeamId, includeDetails: true, cancellationToken);

        // Once accepted or expired, the link stops showing the venue, location and kick-off to anyone outside the two teams.
        if (!match.IsInvitationUsableAt(Clock.Now)
            && !homeTeam.IsMember(userId)
            && !(match.AwayTeamId.HasValue && await _teamRepository.IsMemberAsync(match.AwayTeamId.Value, userId, cancellationToken)))
        {
            throw new BusinessException(ExceptionCodes.Match.InvitationNotFound);
        }

        var homeCoach = homeTeam.GetMemberByUserId(homeTeam.HeadCoachUserId);

        var eligibleTeams = (await _teamRepository.GetListByMemberUserIdAsync(userId, includeDetails: false, cancellationToken))
            .Where(t => t.IsHeadCoach(userId) && t.Id != homeTeam.Id)
            .Select(_teamMapper.ToMatchTeamDto)
            .ToList();

        return new MatchInvitationPreviewDto(
            match.Id,
            _teamMapper.ToMatchTeamDto(homeTeam),
            homeCoach.DisplayName,
            match.Format,
            match.KickoffAt,
            match.DurationMinutes,
            match.Venue is null ? null : _matchMapper.ToDto(match.Venue),
            match.Notes,
            match.InvitationExpiresAt,
            match.IsInvitationUsableAt(Clock.Now),
            eligibleTeams
        );
    }

    [Authorize(MatchPermissions.Accept)]
    public async Task<MatchDto> AcceptInvitationAsync(
        string token,
        MatchInvitationAcceptDto input,
        CancellationToken cancellationToken = default
    )
    {
        var match = await FindByInvitationTokenAsync(token, cancellationToken);
        var awayTeam = await _teamRepository.GetAsync(input.TeamId, includeDetails: false, cancellationToken);
        await EnsureActiveMatchLimitAsync(awayTeam.Id, cancellationToken);

        await _matchManager.AcceptInvitationAsync(match, awayTeam, CurrentUser.GetId(), cancellationToken);

        await _matchRepository.UpdateAsync(match, autoSave: true, cancellationToken);
        return await BuildDtoAsync(match, cancellationToken);
    }

    [Authorize(MatchPermissions.Create)]
    public async Task<MatchDto> RenewInvitationAsync(
        Guid id,
        MatchInvitationRenewDto input,
        CancellationToken cancellationToken = default
    )
    {
        var match = await GetMatchAsync(id, cancellationToken);
        var homeTeam = await _teamRepository.GetAsync(match.HomeTeamId, includeDetails: false, cancellationToken);

        await _matchManager.RenewInvitationAsync(match, homeTeam, CurrentUser.GetId(), input.ValidityHours);

        await _matchRepository.UpdateAsync(match, autoSave: true, cancellationToken);
        return await BuildDtoAsync(match, cancellationToken);
    }

    [Authorize(MatchPermissions.Default)]
    public async Task<MatchDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var match = await GetMatchAsync(id, cancellationToken);
        await _matchManager.EnsureCanViewAsync(match, CurrentUser.GetId(), cancellationToken);
        return await BuildDtoAsync(match, cancellationToken);
    }

    [Authorize(MatchPermissions.Default)]
    public async Task<PagedResultDto<MatchSummaryDto>> GetListAsync(
        MatchListInput input,
        CancellationToken cancellationToken = default
    )
    {
        if (!await _teamRepository.IsMemberAsync(input.TeamId, CurrentUser.GetId(), cancellationToken))
        {
            throw new BusinessException(ExceptionCodes.Team.NotMember);
        }

        var totalCount = await _matchRepository.GetCountByTeamAsync(input.TeamId, input.Status, cancellationToken);
        var matches = await _matchRepository.GetListByTeamAsync(
            input.TeamId,
            input.Status,
            input.SkipCount,
            input.MaxResultCount,
            includeDetails: false,
            cancellationToken
        );

        var teamIds = matches
            .SelectMany(m => new[] { m.HomeTeamId, m.AwayTeamId ?? Guid.Empty })
            .Where(id => id != Guid.Empty)
            .Distinct();
        var teams = (await GetTeamsForDisplayAsync(teamIds, includeDetails: false, cancellationToken)).ToDictionary(t => t.Id);

        return new PagedResultDto<MatchSummaryDto>(
            totalCount,
            matches.Select(m => _matchMapper.ToSummaryDto(m, teams)).ToList()
        );
    }

    [Authorize(MatchPermissions.Update)]
    public async Task<MatchDto> UpdateDetailsAsync(
        Guid id,
        MatchDetailsUpdateDto input,
        CancellationToken cancellationToken = default
    )
    {
        var match = await GetMatchAsync(id, cancellationToken);
        var team = await _matchManager.GetActingTeamAsync(match, CurrentUser.GetId(), cancellationToken: cancellationToken);

        match.UpdateDetails(
            team.Id,
            input.KickoffAt,
            input.DurationMinutes,
            _matchMapper.ToVenue(input.Venue),
            input.Notes,
            Clock.Now
        );

        await _matchRepository.UpdateAsync(match, autoSave: true, cancellationToken);
        return await BuildDtoAsync(match, cancellationToken);
    }

    [Authorize(MatchPermissions.Update)]
    public async Task<MatchDto> SubmitTeamSheetAsync(
        Guid id,
        MatchTeamSheetSubmitDto input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var match = await GetMatchAsync(id, cancellationToken);
        var team = await _matchManager.GetActingTeamAsync(match, userId, includeDetails: true, cancellationToken);
        var lineup = await _lineupRepository.GetAsync(input.LineupId, includeDetails: true, cancellationToken);

        _matchManager.SubmitTeamSheet(match, team, lineup, userId);

        await _matchRepository.UpdateAsync(match, autoSave: true, cancellationToken);
        return await BuildDtoAsync(match, cancellationToken);
    }

    [Authorize(MatchPermissions.Result)]
    public async Task<MatchDto> SubmitResultAsync(
        Guid id,
        MatchResultSubmitDto input,
        CancellationToken cancellationToken = default
    )
    {
        var match = await GetMatchAsync(id, cancellationToken);
        var team = await _matchManager.GetActingTeamAsync(match, CurrentUser.GetId(), cancellationToken: cancellationToken);

        match.ProposeResult(team.Id, input.HomeScore, input.AwayScore, Clock.Now);

        await _matchRepository.UpdateAsync(match, autoSave: true, cancellationToken);
        return await BuildDtoAsync(match, cancellationToken);
    }

    [Authorize(MatchPermissions.Result)]
    public async Task<MatchDto> ConfirmResultAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var match = await GetMatchAsync(id, cancellationToken);
        var team = await _matchManager.GetActingTeamAsync(match, CurrentUser.GetId(), cancellationToken: cancellationToken);

        match.ConfirmResult(team.Id, Clock.Now);

        await _matchRepository.UpdateAsync(match, autoSave: true, cancellationToken);
        return await BuildDtoAsync(match, cancellationToken);
    }

    [Authorize(MatchPermissions.Cancel)]
    public async Task<MatchDto> CancelAsync(Guid id, MatchCancelDto input, CancellationToken cancellationToken = default)
    {
        var match = await GetMatchAsync(id, cancellationToken);
        var team = await _matchManager.GetActingTeamAsync(match, CurrentUser.GetId(), cancellationToken: cancellationToken);

        match.Cancel(team.Id, input.Reason, Clock.Now);

        await _matchRepository.UpdateAsync(match, autoSave: true, cancellationToken);
        return await BuildDtoAsync(match, cancellationToken);
    }

    private async Task<MatchDto> BuildDtoAsync(Match match, CancellationToken cancellationToken)
    {
        var teamIds = new List<Guid> { match.HomeTeamId };
        if (match.AwayTeamId.HasValue)
        {
            teamIds.Add(match.AwayTeamId.Value);
        }

        var teams = await GetTeamsForDisplayAsync(teamIds, includeDetails: true, cancellationToken);
        return _matchMapper.ToDto(match, teams, CurrentUser.GetId(), Clock.Now);
    }

    /// <summary>A disbanded (soft-deleted) team must still show up in its match history.</summary>
    private async Task<List<Team>> GetTeamsForDisplayAsync(
        IEnumerable<Guid> teamIds,
        bool includeDetails,
        CancellationToken cancellationToken
    )
    {
        using (DataFilter.Disable<ISoftDelete>())
        {
            return await _teamRepository.GetListByIdsAsync(teamIds, includeDetails, cancellationToken);
        }
    }

    private Task<Match> GetMatchAsync(Guid id, CancellationToken cancellationToken)
    {
        return _matchRepository.GetAsync(id, includeDetails: true, cancellationToken);
    }

    private async Task<Match> FindByInvitationTokenAsync(string token, CancellationToken cancellationToken)
    {
        return await _matchRepository.FindByInvitationTokenAsync(token, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.Match.InvitationNotFound);
    }

    private async Task EnsureActiveMatchLimitAsync(Guid teamId, CancellationToken cancellationToken)
    {
        if (await _matchRepository.GetActiveCountAsync(teamId, cancellationToken) >= MatchConstants.MaxActivePerTeam)
        {
            throw new BusinessException(ExceptionCodes.Match.TooManyActive).WithData("Max", MatchConstants.MaxActivePerTeam);
        }
    }
}
