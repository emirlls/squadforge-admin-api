using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Caching;
using SquadForge.Dtos.Statistics;
using SquadForge.Entities.Polls;
using SquadForge.Entities.Teams;
using SquadForge.Managers.Matches;
using SquadForge.Permissions.Statistics;
using SquadForge.Repositories.Matches;
using SquadForge.Repositories.Polls;
using SquadForge.Repositories.Teams;
using SquadForge.Statistics;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Users;

namespace SquadForge.Services.Statistics;

[Authorize]
public class StatisticsAppService : SquadForgeAppService, IStatisticsAppService
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMatchRepository _matchRepository;
    private readonly IPollRepository _pollRepository;
    private readonly MatchManager _matchManager;
    private readonly TeamStatisticsCalculator _teamStatisticsCalculator;
    private readonly MatchStatisticsBuilder _matchStatisticsBuilder;
    private readonly TeamStatisticsCache _teamStatisticsCache;

    public StatisticsAppService(
        ITeamRepository teamRepository,
        IMatchRepository matchRepository,
        IPollRepository pollRepository,
        MatchManager matchManager,
        TeamStatisticsCalculator teamStatisticsCalculator,
        MatchStatisticsBuilder matchStatisticsBuilder,
        TeamStatisticsCache teamStatisticsCache
    )
    {
        _teamRepository = teamRepository;
        _matchRepository = matchRepository;
        _pollRepository = pollRepository;
        _matchManager = matchManager;
        _teamStatisticsCalculator = teamStatisticsCalculator;
        _matchStatisticsBuilder = matchStatisticsBuilder;
        _teamStatisticsCache = teamStatisticsCache;
    }

    [Authorize(StatisticsPermissions.Default)]
    public async Task<TeamStatisticsDto> GetTeamStatisticsAsync(Guid teamId, CancellationToken cancellationToken = default)
    {
        var team = await _teamRepository.GetAsync(teamId, includeDetails: true, cancellationToken);
        team.EnsureIsMember(CurrentUser.GetId());

        return await _teamStatisticsCache.GetOrAddAsync(
            teamId,
            async () =>
            {
                var matches = await _matchRepository.GetCompletedByTeamAsync(teamId, includeDetails: true, cancellationToken);
                var reviews = await _pollRepository.GetClosedMatchReviewsAsync(teamId, cancellationToken: cancellationToken);
                return _teamStatisticsCalculator.Calculate(team, matches, reviews, Clock.Now);
            },
            cancellationToken
        );
    }

    [Authorize(StatisticsPermissions.Default)]
    public async Task<MatchStatisticsDto> GetMatchStatisticsAsync(Guid matchId, CancellationToken cancellationToken = default)
    {
        var match = await _matchRepository.GetAsync(matchId, includeDetails: true, cancellationToken);
        await _matchManager.EnsureCanViewAsync(match, CurrentUser.GetId(), cancellationToken);

        Team homeTeam;
        Team? awayTeam = null;
        using (DataFilter.Disable<ISoftDelete>())
        {
            homeTeam = await _teamRepository.GetAsync(match.HomeTeamId, includeDetails: true, cancellationToken);
            if (match.AwayTeamId.HasValue)
            {
                awayTeam = await _teamRepository.GetAsync(match.AwayTeamId.Value, includeDetails: true, cancellationToken);
            }
        }

        var reviews = new List<Poll>(await _pollRepository.GetClosedMatchReviewsAsync(homeTeam.Id, matchId, cancellationToken));
        if (awayTeam is not null)
        {
            reviews.AddRange(await _pollRepository.GetClosedMatchReviewsAsync(awayTeam.Id, matchId, cancellationToken));
        }

        var headToHead = awayTeam is null
            ? []
            : await _matchRepository.GetCompletedBetweenAsync(homeTeam.Id, awayTeam.Id, cancellationToken);

        return _matchStatisticsBuilder.Build(match, homeTeam, awayTeam, reviews, headToHead.ToList());
    }
}
