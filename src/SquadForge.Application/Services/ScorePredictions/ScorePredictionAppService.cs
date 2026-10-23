using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Constants;
using SquadForge.Dtos.ScorePredictions;
using SquadForge.Entities.Matches;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Etos.ScorePredictions;
using SquadForge.Managers.ScorePredictions;
using SquadForge.Permissions.ScorePredictions;
using SquadForge.Predictions;
using SquadForge.Profiles.ScorePredictions;
using SquadForge.Repositories.Matches;
using SquadForge.Repositories.ScorePredictions;
using SquadForge.Repositories.Teams;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Users;

namespace SquadForge.Services.ScorePredictions;

[Authorize]
public class ScorePredictionAppService : SquadForgeAppService, IScorePredictionAppService
{
    private static readonly MatchStatus[] UpcomingStatuses = [MatchStatus.Scheduled, MatchStatus.ResultPending];
    private static readonly MatchStatus[] FinishedStatuses = [MatchStatus.Completed];

    private readonly ITeamRepository _teamRepository;
    private readonly IMatchRepository _matchRepository;
    private readonly IScorePredictionRepository _predictionRepository;
    private readonly ScorePredictionManager _predictionManager;
    private readonly MatchForecastService _forecastService;
    private readonly ScorePredictionMapper _predictionMapper;
    private readonly IDistributedEventBus _distributedEventBus;

    public ScorePredictionAppService(
        ITeamRepository teamRepository,
        IMatchRepository matchRepository,
        IScorePredictionRepository predictionRepository,
        ScorePredictionManager predictionManager,
        MatchForecastService forecastService,
        ScorePredictionMapper predictionMapper,
        IDistributedEventBus distributedEventBus
    )
    {
        _teamRepository = teamRepository;
        _matchRepository = matchRepository;
        _predictionRepository = predictionRepository;
        _predictionManager = predictionManager;
        _forecastService = forecastService;
        _predictionMapper = predictionMapper;
        _distributedEventBus = distributedEventBus;
    }

    [Authorize(ScorePredictionPermissions.Default)]
    public async Task<PagedResultDto<MatchPredictionsDto>> GetListAsync(
        Guid teamId,
        ScorePredictionListInput input,
        CancellationToken cancellationToken = default
    )
    {
        var team = await GetTeamOfCurrentUserAsync(teamId, cancellationToken);
        var statuses = input.Finished ? FinishedStatuses : UpcomingStatuses;

        var totalCount = await _matchRepository.GetCountByStatusesAsync(teamId, statuses, cancellationToken);
        var matches = await _matchRepository.GetListByStatusesAsync(
            teamId,
            statuses,
            soonestFirst: !input.Finished,
            input.SkipCount,
            input.MaxResultCount,
            cancellationToken
        );
        var predictions = await _predictionRepository.GetListByTeamAsync(teamId, matches.Select(m => m.Id), cancellationToken);
        var teams = await GetTeamsForDisplayAsync(matches, cancellationToken);

        var items = matches
            .Select(match => _predictionMapper.ToDto(match, teams, team, predictions, CurrentUser.GetId(), _predictionManager.IsOpenFor(match)))
            .ToList();

        return new PagedResultDto<MatchPredictionsDto>(totalCount, items);
    }

    [Authorize(ScorePredictionPermissions.Default)]
    public async Task<MatchPredictionsDto> GetAsync(Guid teamId, Guid matchId, CancellationToken cancellationToken = default)
    {
        var team = await GetTeamOfCurrentUserAsync(teamId, cancellationToken);
        var match = await GetMatchOfTeamAsync(matchId, team, includeDetails: false, cancellationToken);

        return await BuildDtoAsync(match, team, cancellationToken);
    }

    [Authorize(ScorePredictionPermissions.Predict)]
    public async Task<MatchPredictionsDto> SubmitAsync(
        Guid teamId,
        Guid matchId,
        ScorePredictionSubmitDto input,
        CancellationToken cancellationToken = default
    )
    {
        var team = await _teamRepository.GetAsync(teamId, includeDetails: true, cancellationToken);
        var match = await _matchRepository.GetAsync(matchId, includeDetails: false, cancellationToken);

        var prediction = await _predictionManager.SubmitAsync(
            match,
            team,
            CurrentUser.GetId(),
            input.HomeScore,
            input.AwayScore,
            cancellationToken
        );

        await _distributedEventBus.PublishAsync(new ScorePredictionSubmittedEto
        {
            MatchId = match.Id,
            TeamId = team.Id,
            TeamMemberId = prediction.TeamMemberId,
            HomeScore = prediction.HomeScore,
            AwayScore = prediction.AwayScore
        });

        return await BuildDtoAsync(match, team, cancellationToken);
    }

    /// <summary>Only for matches still to be played; afterwards the forecast would already know the result.</summary>
    [Authorize(ScorePredictionPermissions.Default)]
    public async Task<ScoreForecastDto> GetForecastAsync(Guid teamId, Guid matchId, CancellationToken cancellationToken = default)
    {
        var team = await GetTeamOfCurrentUserAsync(teamId, cancellationToken);
        var match = await GetMatchOfTeamAsync(matchId, team, includeDetails: true, cancellationToken);
        if (match.IsFinished)
        {
            throw new BusinessException(ExceptionCodes.ScorePrediction.Closed);
        }

        return _predictionMapper.ToDto(await _forecastService.ForecastAsync(match, cancellationToken));
    }

    [Authorize(ScorePredictionPermissions.Default)]
    public async Task<ListResultDto<PredictionStandingDto>> GetLeaderboardAsync(
        Guid teamId,
        CancellationToken cancellationToken = default
    )
    {
        var team = await GetTeamOfCurrentUserAsync(teamId, cancellationToken);
        var standings = await _predictionRepository.GetStandingsAsync(teamId, cancellationToken);

        return new ListResultDto<PredictionStandingDto>(_predictionMapper.ToLeaderboard(team, standings));
    }

    private async Task<MatchPredictionsDto> BuildDtoAsync(Match match, Team team, CancellationToken cancellationToken)
    {
        var predictions = await _predictionRepository.GetListByTeamAsync(team.Id, [match.Id], cancellationToken);
        var teams = await GetTeamsForDisplayAsync([match], cancellationToken);

        return _predictionMapper.ToDto(match, teams, team, predictions, CurrentUser.GetId(), _predictionManager.IsOpenFor(match));
    }

    private async Task<Team> GetTeamOfCurrentUserAsync(Guid teamId, CancellationToken cancellationToken)
    {
        var team = await _teamRepository.GetAsync(teamId, includeDetails: true, cancellationToken);
        team.EnsureIsMember(CurrentUser.GetId());
        return team;
    }

    private async Task<Match> GetMatchOfTeamAsync(Guid matchId, Team team, bool includeDetails, CancellationToken cancellationToken)
    {
        var match = await _matchRepository.GetAsync(matchId, includeDetails, cancellationToken);
        if (!match.IsParticipant(team.Id))
        {
            throw new BusinessException(ExceptionCodes.Match.NotParticipantMember);
        }

        return match;
    }

    /// <summary>Both teams of each match, including a rival team that has since been deleted.</summary>
    private async Task<Dictionary<Guid, Team>> GetTeamsForDisplayAsync(IEnumerable<Match> matches, CancellationToken cancellationToken)
    {
        var teamIds = matches
            .SelectMany(m => m.AwayTeamId.HasValue ? new[] { m.HomeTeamId, m.AwayTeamId.Value } : [m.HomeTeamId])
            .Distinct()
            .ToList();

        using (DataFilter.Disable<ISoftDelete>())
        {
            return (await _teamRepository.GetListByIdsAsync(teamIds, includeDetails: false, cancellationToken)).ToDictionary(t => t.Id);
        }
    }
}
