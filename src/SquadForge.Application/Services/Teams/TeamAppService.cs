using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Constants;
using SquadForge.Dtos.Teams;
using SquadForge.Entities.Teams;
using SquadForge.Extensions;
using SquadForge.Links;
using SquadForge.Managers.Teams;
using SquadForge.Permissions.Teams;
using SquadForge.Profiles.Teams;
using SquadForge.Repositories.Teams;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Content;
using Volo.Abp.Users;

namespace SquadForge.Services.Teams;

[Authorize]
public class TeamAppService : SquadForgeAppService, ITeamAppService
{
    private readonly ITeamRepository _teamRepository;
    private readonly TeamManager _teamManager;
    private readonly TeamLogoManager _teamLogoManager;
    private readonly TeamMapper _teamMapper;
    private readonly IProfilePhotoUrlProvider _photoUrlProvider;

    public TeamAppService(
        ITeamRepository teamRepository,
        TeamManager teamManager,
        TeamLogoManager teamLogoManager,
        TeamMapper teamMapper,
        IProfilePhotoUrlProvider photoUrlProvider
    )
    {
        _teamRepository = teamRepository;
        _teamManager = teamManager;
        _teamLogoManager = teamLogoManager;
        _teamMapper = teamMapper;
        _photoUrlProvider = photoUrlProvider;
    }

    [Authorize(TeamPermissions.Create)]
    public async Task<TeamDto> CreateAsync(TeamCreateDto input, CancellationToken cancellationToken = default)
    {
        var team = await _teamManager.CreateAsync(
            input.Name,
            CurrentUser.GetId(),
            input.DisplayName.TrimToNull() ?? CurrentUser.GetDisplayName(),
            cancellationToken
        );
        team.UpdateProfile(input.Name, input.ShortName, input.Description, input.HomeGround, input.PrimaryColor, input.SecondaryColor, input.CityCode);

        await _teamRepository.InsertAsync(team, autoSave: true, cancellationToken);
        return await ToDtoAsync(team, cancellationToken);
    }

    [Authorize(TeamPermissions.Default)]
    public async Task<TeamDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var team = await GetTeamAsync(id, cancellationToken);
        team.EnsureIsMember(CurrentUser.GetId());
        return await ToDtoAsync(team, cancellationToken);
    }

    [Authorize(TeamPermissions.Default)]
    public async Task<List<TeamSummaryDto>> GetMyTeamsAsync(CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var teams = await _teamRepository.GetListByMemberUserIdAsync(userId, includeDetails: true, cancellationToken);

        return teams
            .OrderBy(t => t.Name, StringComparer.CurrentCulture)
            .Select(t => _teamMapper.ToSummaryDto(t, userId))
            .ToList();
    }

    [Authorize(TeamPermissions.ViewAll)]
    public async Task<PagedResultDto<TeamSummaryDto>> GetAllAsync(
        TeamAdminListInput input,
        CancellationToken cancellationToken = default
    )
    {
        var totalCount = await _teamRepository.GetCountAsync(input.Filter, cancellationToken);
        var teams = await _teamRepository.GetPagedListAsync(
            input.Filter,
            input.SkipCount,
            input.MaxResultCount,
            includeDetails: true,
            cancellationToken
        );

        return new PagedResultDto<TeamSummaryDto>(
            totalCount,
            teams.Select(t => _teamMapper.ToSummaryDto(t, currentUserId: null)).ToList()
        );
    }

    [Authorize(TeamPermissions.Update)]
    public async Task<TeamDto> UpdateAsync(Guid id, TeamUpdateDto input, CancellationToken cancellationToken = default)
    {
        var team = await GetTeamAsync(id, cancellationToken);
        team.EnsureIsHeadCoach(CurrentUser.GetId());

        team.UpdateProfile(input.Name, input.ShortName, input.Description, input.HomeGround, input.PrimaryColor, input.SecondaryColor, input.CityCode);

        await _teamRepository.UpdateAsync(team, autoSave: true, cancellationToken);
        return await ToDtoAsync(team, cancellationToken);
    }

    [Authorize(TeamPermissions.Delete)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var team = await GetTeamAsync(id, cancellationToken);
        await _teamManager.EnsureCanDeleteAsync(team, CurrentUser.GetId(), cancellationToken);
        await _teamRepository.DeleteAsync(team, cancellationToken: cancellationToken);
    }

    [Authorize(TeamPermissions.Update)]
    public async Task<TeamDto> UploadLogoAsync(
        Guid id,
        IRemoteStreamContent file,
        CancellationToken cancellationToken = default
    )
    {
        var team = await GetTeamAsync(id, cancellationToken);
        team.EnsureIsHeadCoach(CurrentUser.GetId());

        await using (var content = file.GetStream())
        {
            await _teamLogoManager.SetAsync(team, content, cancellationToken);
        }

        await _teamRepository.UpdateAsync(team, autoSave: true, cancellationToken);
        return await ToDtoAsync(team, cancellationToken);
    }

    [Authorize(TeamPermissions.Update)]
    public async Task DeleteLogoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var team = await GetTeamAsync(id, cancellationToken);
        team.EnsureIsHeadCoach(CurrentUser.GetId());

        await _teamLogoManager.RemoveAsync(team);
        await _teamRepository.UpdateAsync(team, autoSave: true, cancellationToken);
    }

    [AllowAnonymous]
    public async Task<IRemoteStreamContent> GetLogoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var team = await _teamRepository.GetAsync(id, includeDetails: false, cancellationToken);
        var logo = await _teamLogoManager.GetAsync(team, cancellationToken)
                   ?? throw new BusinessException(ExceptionCodes.TeamLogo.NotFound);

        return new RemoteStreamContent(logo.Content, logo.FileName, logo.ContentType);
    }

    /// <summary>Players edit their own player card; the head coach can edit anyone's.</summary>
    [Authorize(TeamPermissions.Update)]
    public async Task<TeamMemberDto> UpdateMemberAsync(
        Guid id,
        Guid memberId,
        TeamMemberUpdateDto input,
        CancellationToken cancellationToken = default
    )
    {
        var team = await GetTeamAsync(id, cancellationToken);
        var userId = CurrentUser.GetId();
        team.EnsureIsMember(userId);

        if (team.GetMember(memberId).UserId != userId)
        {
            team.EnsureIsHeadCoach(userId);
        }

        team.UpdateMemberProfile(
            memberId,
            input.DisplayName,
            input.ShirtNumber,
            input.PrimaryPosition,
            input.SecondaryPosition,
            input.PreferredFoot
        );

        await _teamRepository.UpdateAsync(team, autoSave: true, cancellationToken);

        var member = team.GetMember(memberId);
        var photoUrls = await _photoUrlProvider.GetUrlsAsync([member.UserId], cancellationToken);
        return _teamMapper.ToMemberDto(member, photoUrls.GetValueOrDefault(member.UserId));
    }

    [Authorize(TeamPermissions.ManageMembers)]
    public async Task RemoveMemberAsync(Guid id, Guid memberId, CancellationToken cancellationToken = default)
    {
        var team = await GetTeamAsync(id, cancellationToken);
        team.EnsureIsHeadCoach(CurrentUser.GetId());

        team.RemoveMember(memberId);
        await _teamRepository.UpdateAsync(team, autoSave: true, cancellationToken);
    }

    [Authorize(TeamPermissions.Default)]
    public async Task LeaveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var team = await GetTeamAsync(id, cancellationToken);

        team.Leave(CurrentUser.GetId());
        await _teamRepository.UpdateAsync(team, autoSave: true, cancellationToken);
    }

    [Authorize(TeamPermissions.ManageMembers)]
    public async Task<TeamDto> TransferHeadCoachAsync(Guid id, Guid memberId, CancellationToken cancellationToken = default)
    {
        var team = await GetTeamAsync(id, cancellationToken);

        await _teamManager.TransferHeadCoachAsync(team, CurrentUser.GetId(), memberId, cancellationToken);
        await _teamRepository.UpdateAsync(team, autoSave: true, cancellationToken);
        return await ToDtoAsync(team, cancellationToken);
    }

    private async Task<TeamDto> ToDtoAsync(Team team, CancellationToken cancellationToken)
    {
        var photoUrls = await _photoUrlProvider.GetUrlsAsync(team.Members.Select(m => m.UserId), cancellationToken);
        return _teamMapper.ToDto(team, photoUrls);
    }

    private Task<Team> GetTeamAsync(Guid id, CancellationToken cancellationToken)
    {
        return _teamRepository.GetAsync(id, includeDetails: true, cancellationToken);
    }
}
