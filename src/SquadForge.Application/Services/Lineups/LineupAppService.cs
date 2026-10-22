using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Constants;
using SquadForge.Dtos.Lineups;
using SquadForge.Entities.Lineups;
using SquadForge.Entities.Teams;
using SquadForge.Etos.Lineups;
using SquadForge.Formations;
using SquadForge.Managers.Lineups;
using SquadForge.Permissions.Lineups;
using SquadForge.Profiles.Lineups;
using SquadForge.Repositories.Lineups;
using SquadForge.Repositories.Teams;
using SquadForge.Suggestions;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Users;

namespace SquadForge.Services.Lineups;

[Authorize]
public class LineupAppService : SquadForgeAppService, ILineupAppService
{
    private readonly ITeamRepository _teamRepository;
    private readonly ILineupRepository _lineupRepository;
    private readonly LineupManager _lineupManager;
    private readonly LineupSuggestionService _suggestionService;
    private readonly IFormationCatalog _formationCatalog;
    private readonly LineupMapper _lineupMapper;
    private readonly IDistributedEventBus _distributedEventBus;

    public LineupAppService(
        ITeamRepository teamRepository,
        ILineupRepository lineupRepository,
        LineupManager lineupManager,
        LineupSuggestionService suggestionService,
        IFormationCatalog formationCatalog,
        LineupMapper lineupMapper,
        IDistributedEventBus distributedEventBus
    )
    {
        _teamRepository = teamRepository;
        _lineupRepository = lineupRepository;
        _lineupManager = lineupManager;
        _suggestionService = suggestionService;
        _formationCatalog = formationCatalog;
        _lineupMapper = lineupMapper;
        _distributedEventBus = distributedEventBus;
    }

    [Authorize(LineupPermissions.Default)]
    public async Task<List<LineupSummaryDto>> GetListAsync(Guid teamId, CancellationToken cancellationToken = default)
    {
        var team = await GetTeamAsync(teamId, cancellationToken);
        team.EnsureIsMember(CurrentUser.GetId());

        var lineups = await _lineupRepository.GetListByTeamAsync(teamId, includeDetails: true, cancellationToken);
        return lineups.Select(_lineupMapper.ToSummaryDto).ToList();
    }

    [Authorize(LineupPermissions.Default)]
    public async Task<LineupDto> GetAsync(Guid teamId, Guid lineupId, CancellationToken cancellationToken = default)
    {
        var team = await GetTeamAsync(teamId, cancellationToken);
        team.EnsureIsMember(CurrentUser.GetId());

        var lineup = await GetLineupAsync(teamId, lineupId, cancellationToken);
        return _lineupMapper.ToDto(lineup, team);
    }

    [Authorize(LineupPermissions.Create)]
    public async Task<LineupDto> CreateAsync(Guid teamId, LineupCreateDto input, CancellationToken cancellationToken = default)
    {
        var team = await GetTeamAsync(teamId, cancellationToken);
        var existing = await _lineupRepository.GetListByTeamAsync(teamId, cancellationToken: cancellationToken);
        if (existing.Count >= LineupConstants.MaxPerTeam)
        {
            throw new BusinessException(ExceptionCodes.Lineup.LimitReached).WithData("Max", LineupConstants.MaxPerTeam);
        }

        var lineup = _lineupManager.Create(team, CurrentUser.GetId(), input.Name, input.FormationCode);

        await _lineupRepository.InsertAsync(lineup, autoSave: true, cancellationToken);
        return _lineupMapper.ToDto(lineup, team);
    }

    [Authorize(LineupPermissions.Update)]
    public async Task<LineupDto> UpdateAsync(
        Guid teamId,
        Guid lineupId,
        LineupUpdateDto input,
        CancellationToken cancellationToken = default
    )
    {
        var (team, lineup) = await GetManageableLineupAsync(teamId, lineupId, cancellationToken);

        lineup.UpdateDetails(input.Name, input.Notes);
        _lineupManager.ChangeFormation(lineup, input.FormationCode);
        _lineupManager.Arrange(
            lineup,
            team,
            input.Slots.ToDictionary(s => s.SlotIndex, s => s.TeamMemberId),
            input.SubstituteMemberIds,
            input.CaptainMemberId
        );

        await _lineupRepository.UpdateAsync(lineup, autoSave: true, cancellationToken);
        return _lineupMapper.ToDto(lineup, team);
    }

    [Authorize(LineupPermissions.Update)]
    public async Task<LineupDto> AssignSlotAsync(
        Guid teamId,
        Guid lineupId,
        int slotIndex,
        LineupSlotUpdateDto input,
        CancellationToken cancellationToken = default
    )
    {
        var (team, lineup) = await GetManageableLineupAsync(teamId, lineupId, cancellationToken);

        _lineupManager.AssignPlayer(lineup, team, slotIndex, input.TeamMemberId);

        await _lineupRepository.UpdateAsync(lineup, autoSave: true, cancellationToken);
        return _lineupMapper.ToDto(lineup, team);
    }

    [Authorize(LineupPermissions.Delete)]
    public async Task DeleteAsync(Guid teamId, Guid lineupId, CancellationToken cancellationToken = default)
    {
        var (_, lineup) = await GetManageableLineupAsync(teamId, lineupId, cancellationToken);

        await _lineupRepository.DeleteAsync(lineup, cancellationToken: cancellationToken);
        await _distributedEventBus.PublishAsync(new LineupChangedEto
        {
            TeamId = teamId,
            LineupId = lineupId,
            IsDeleted = true
        });
    }

    /// <summary>Best line-up for tonight's players, computed from the voted skill ratings.</summary>
    [Authorize(LineupPermissions.Suggest)]
    public async Task<LineupSuggestionDto> SuggestAsync(
        Guid teamId,
        LineupSuggestionRequestDto input,
        CancellationToken cancellationToken = default
    )
    {
        var team = await GetTeamAsync(teamId, cancellationToken);
        team.EnsureIsHeadCoach(CurrentUser.GetId());

        var formation = _formationCatalog.Get(input.FormationCode);
        var suggestion = _suggestionService.Suggest(formation, GetAvailablePlayers(team, input.AvailableMemberIds));

        return _lineupMapper.ToSuggestionDto(suggestion, formation, team);
    }

    private static IReadOnlyCollection<TeamMember> GetAvailablePlayers(Team team, IReadOnlyList<Guid>? availableMemberIds)
    {
        if (availableMemberIds is null || availableMemberIds.Count == 0)
        {
            return team.Members;
        }

        foreach (var memberId in availableMemberIds)
        {
            if (!team.HasMember(memberId))
            {
                throw new BusinessException(ExceptionCodes.Lineup.MemberNotInTeam).WithData("MemberId", memberId);
            }
        }

        return availableMemberIds.Distinct().Select(team.GetMember).ToList();
    }

    private async Task<(Team Team, Lineup Lineup)> GetManageableLineupAsync(
        Guid teamId,
        Guid lineupId,
        CancellationToken cancellationToken
    )
    {
        var team = await GetTeamAsync(teamId, cancellationToken);
        var lineup = await GetLineupAsync(teamId, lineupId, cancellationToken);
        _lineupManager.EnsureCanManage(lineup, team, CurrentUser.GetId());
        return (team, lineup);
    }

    private Task<Team> GetTeamAsync(Guid teamId, CancellationToken cancellationToken)
    {
        return _teamRepository.GetAsync(teamId, includeDetails: true, cancellationToken);
    }

    private async Task<Lineup> GetLineupAsync(Guid teamId, Guid lineupId, CancellationToken cancellationToken)
    {
        var lineup = await _lineupRepository.GetAsync(lineupId, includeDetails: true, cancellationToken);
        if (lineup.TeamId != teamId)
        {
            throw new EntityNotFoundException(typeof(Lineup), lineupId);
        }

        return lineup;
    }
}
