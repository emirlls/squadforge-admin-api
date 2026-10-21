using System;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Entities.Teams;
using SquadForge.Repositories.Matches;
using SquadForge.Repositories.Teams;
using SquadForge.Settings;
using Volo.Abp;
using Volo.Abp.Domain.Services;
using Volo.Abp.Settings;

namespace SquadForge.Managers.Teams;

public class TeamManager : DomainService
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMatchRepository _matchRepository;
    private readonly ISettingProvider _settingProvider;

    public TeamManager(
        ITeamRepository teamRepository,
        IMatchRepository matchRepository,
        ISettingProvider settingProvider
    )
    {
        _teamRepository = teamRepository;
        _matchRepository = matchRepository;
        _settingProvider = settingProvider;
    }

    /// <summary>The creator becomes the head coach (teknik direktör) of the new team.</summary>
    public async Task<Team> CreateAsync(
        string name,
        Guid headCoachUserId,
        string headCoachDisplayName,
        CancellationToken cancellationToken = default
    )
    {
        await EnsureCanCoachAnotherTeamAsync(headCoachUserId, cancellationToken);

        return new Team(
            GuidGenerator.Create(),
            name,
            headCoachUserId,
            GuidGenerator.Create(),
            headCoachDisplayName,
            Clock.Now,
            CurrentTenant.Id
        );
    }

    public async Task<TeamMember> AddMemberAsync(Team team, Guid userId, string displayName)
    {
        var maxSquadSize = await _settingProvider.GetAsync<int>(SquadForgeSettings.MaxSquadSize);
        return team.AddMember(GuidGenerator.Create(), userId, displayName, Clock.Now, maxSquadSize);
    }

    public async Task TransferHeadCoachAsync(
        Team team,
        Guid requestedByUserId,
        Guid newHeadCoachMemberId,
        CancellationToken cancellationToken = default
    )
    {
        team.EnsureIsHeadCoach(requestedByUserId);
        var newHeadCoach = team.GetMember(newHeadCoachMemberId);
        await EnsureCanCoachAnotherTeamAsync(newHeadCoach.UserId, cancellationToken);
        team.TransferHeadCoach(newHeadCoachMemberId);
    }

    /// <summary>A team with an upcoming or unsettled match cannot be disbanded; cancel the match first.</summary>
    public async Task EnsureCanDeleteAsync(Team team, Guid requestedByUserId, CancellationToken cancellationToken = default)
    {
        team.EnsureIsHeadCoach(requestedByUserId);

        if (await _matchRepository.HasActiveMatchesAsync(team.Id, cancellationToken))
        {
            throw new BusinessException(ExceptionCodes.Team.HasActiveMatches);
        }
    }

    private async Task EnsureCanCoachAnotherTeamAsync(Guid userId, CancellationToken cancellationToken)
    {
        var limit = await _settingProvider.GetAsync<int>(SquadForgeSettings.MaxCoachedTeamsPerUser);
        if (await _teamRepository.CountCoachedByUserAsync(userId, cancellationToken) >= limit)
        {
            throw new BusinessException(ExceptionCodes.Team.CoachedTeamLimitReached).WithData("Max", limit);
        }
    }
}
