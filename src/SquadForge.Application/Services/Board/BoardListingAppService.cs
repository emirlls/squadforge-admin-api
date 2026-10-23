using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Board;
using SquadForge.Constants;
using SquadForge.Dtos.Board;
using SquadForge.Entities.Board;
using SquadForge.Managers.Board;
using SquadForge.Models.Board;
using SquadForge.Permissions.Board;
using SquadForge.Repositories.Board;
using SquadForge.Repositories.PlayerProfiles;
using SquadForge.Repositories.Teams;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Users;

namespace SquadForge.Services.Board;

[Authorize]
public class BoardListingAppService : SquadForgeAppService, IBoardListingAppService
{
    private readonly IBoardListingRepository _listingRepository;
    private readonly IPlayerProfileRepository _profileRepository;
    private readonly ITeamRepository _teamRepository;
    private readonly BoardManager _boardManager;
    private readonly BoardListingDtoBuilder _listingDtoBuilder;

    public BoardListingAppService(
        IBoardListingRepository listingRepository,
        IPlayerProfileRepository profileRepository,
        ITeamRepository teamRepository,
        BoardManager boardManager,
        BoardListingDtoBuilder listingDtoBuilder
    )
    {
        _listingRepository = listingRepository;
        _profileRepository = profileRepository;
        _teamRepository = teamRepository;
        _boardManager = boardManager;
        _listingDtoBuilder = listingDtoBuilder;
    }

    /// <summary>
    /// Only players who follow the board see it, and only for their city, so nobody scrolls through every city's calls.
    /// Listings of the player's own teams are left out.
    /// </summary>
    [Authorize(BoardPermissions.Default)]
    public async Task<PagedResultDto<BoardListingDto>> GetFeedAsync(
        PagedResultRequestDto input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var profile = await _profileRepository.FindByUserIdAsync(userId, cancellationToken);
        if (profile is not { FollowsOpenBoard: true, CityCode: { } cityCode })
        {
            throw new BusinessException(ExceptionCodes.Board.FeedNotEnabled);
        }

        var myTeamIds = (await _teamRepository.GetListByMemberUserIdAsync(userId, includeDetails: false, cancellationToken))
            .Select(t => t.Id)
            .ToList();
        var now = Clock.Now;
        var totalCount = await _listingRepository.GetOpenCountByCityAsync(cityCode, now, myTeamIds, cancellationToken);
        var listings = await _listingRepository.GetOpenListByCityAsync(
            cityCode,
            now,
            myTeamIds,
            input.SkipCount,
            input.MaxResultCount,
            cancellationToken
        );

        return new PagedResultDto<BoardListingDto>(
            totalCount,
            await _listingDtoBuilder.BuildListAsync(listings, userId, cancellationToken));
    }

    [Authorize(BoardPermissions.Default)]
    public async Task<BoardListingDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var listing = await _listingRepository.GetAsync(id, includeDetails: false, cancellationToken);
        return await _listingDtoBuilder.BuildAsync(listing, CurrentUser.GetId(), cancellationToken);
    }

    /// <summary>The team's own calls, for its members; the head coach also sees the application counts.</summary>
    [Authorize(BoardPermissions.Default)]
    public async Task<PagedResultDto<BoardListingDto>> GetTeamListAsync(
        Guid teamId,
        PagedResultRequestDto input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var team = await _teamRepository.GetAsync(teamId, includeDetails: true, cancellationToken);
        team.EnsureIsMember(userId);

        var totalCount = await _listingRepository.GetCountByTeamAsync(teamId, cancellationToken);
        var listings = await _listingRepository.GetListByTeamAsync(teamId, input.SkipCount, input.MaxResultCount, cancellationToken);

        return new PagedResultDto<BoardListingDto>(
            totalCount,
            await _listingDtoBuilder.BuildListAsync(listings, userId, cancellationToken));
    }

    [Authorize(BoardPermissions.Manage)]
    public async Task<BoardListingDto> PublishAsync(
        Guid teamId,
        BoardListingCreateDto input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var team = await _teamRepository.GetAsync(teamId, includeDetails: true, cancellationToken);

        var listing = _boardManager.Publish(team, userId, new BoardListingModel(
            input.Title,
            input.Description,
            input.Location,
            input.StartsAt,
            input.PlayersNeeded,
            input.WantedLine));

        await EnsureOpenLimitAsync(team.Id, cancellationToken);
        await _listingRepository.InsertAsync(listing, autoSave: true, cancellationToken);
        return await _listingDtoBuilder.BuildAsync(listing, userId, cancellationToken);
    }

    [Authorize(BoardPermissions.Manage)]
    public async Task<BoardListingDto> CloseAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var listing = await _listingRepository.GetAsync(id, includeDetails: false, cancellationToken);
        var team = await _teamRepository.GetAsync(listing.TeamId, includeDetails: true, cancellationToken);
        _boardManager.EnsureCanManage(listing, team, userId);

        listing.Close(Clock.Now);
        await _listingRepository.UpdateAsync(listing, autoSave: true, cancellationToken);
        return await _listingDtoBuilder.BuildAsync(listing, userId, cancellationToken);
    }

    private async Task EnsureOpenLimitAsync(Guid teamId, CancellationToken cancellationToken)
    {
        if (await _listingRepository.GetOpenCountByTeamAsync(teamId, Clock.Now, cancellationToken) >= BoardConstants.MaxOpenPerTeam)
        {
            throw new BusinessException(ExceptionCodes.Board.TooManyOpen).WithData("Max", BoardConstants.MaxOpenPerTeam);
        }
    }
}
