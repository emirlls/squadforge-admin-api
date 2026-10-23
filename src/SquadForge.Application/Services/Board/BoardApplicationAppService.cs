using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Board;
using SquadForge.Dtos.Board;
using SquadForge.Dtos.PlayerCards;
using SquadForge.Entities.Board;
using SquadForge.Extensions;
using SquadForge.Links;
using SquadForge.Managers.Board;
using SquadForge.Models.Board;
using SquadForge.Permissions.Board;
using SquadForge.PlayerCards;
using SquadForge.Profiles.Board;
using SquadForge.Repositories.Board;
using SquadForge.Repositories.Teams;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Users;

namespace SquadForge.Services.Board;

[Authorize]
public class BoardApplicationAppService : SquadForgeAppService, IBoardApplicationAppService
{
    private readonly IBoardListingRepository _listingRepository;
    private readonly IBoardApplicationRepository _applicationRepository;
    private readonly ITeamRepository _teamRepository;
    private readonly BoardManager _boardManager;
    private readonly BoardMapper _boardMapper;
    private readonly BoardListingDtoBuilder _listingDtoBuilder;
    private readonly PlayerCardProvider _cardProvider;
    private readonly IProfilePhotoUrlProvider _photoUrlProvider;

    public BoardApplicationAppService(
        IBoardListingRepository listingRepository,
        IBoardApplicationRepository applicationRepository,
        ITeamRepository teamRepository,
        BoardManager boardManager,
        BoardMapper boardMapper,
        BoardListingDtoBuilder listingDtoBuilder,
        PlayerCardProvider cardProvider,
        IProfilePhotoUrlProvider photoUrlProvider
    )
    {
        _listingRepository = listingRepository;
        _applicationRepository = applicationRepository;
        _teamRepository = teamRepository;
        _boardManager = boardManager;
        _boardMapper = boardMapper;
        _listingDtoBuilder = listingDtoBuilder;
        _cardProvider = cardProvider;
        _photoUrlProvider = photoUrlProvider;
    }

    [Authorize(BoardPermissions.Apply)]
    public async Task<BoardListingDto> ApplyAsync(
        Guid listingId,
        BoardApplyDto input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var listing = await _listingRepository.GetAsync(listingId, includeDetails: false, cancellationToken);
        var team = await _teamRepository.GetAsync(listing.TeamId, includeDetails: true, cancellationToken);

        await _boardManager.ApplyAsync(listing, team, userId, CurrentUser.GetDisplayName(), new BoardApplicationModel(
            input.Age,
            input.Position,
            input.Message,
            input.ContactPhone,
            input.SharesPlayerCard), cancellationToken);

        return await _listingDtoBuilder.BuildAsync(listing, userId, cancellationToken);
    }

    [Authorize(BoardPermissions.Apply)]
    public async Task WithdrawAsync(Guid listingId, CancellationToken cancellationToken = default)
    {
        var listing = await _listingRepository.GetAsync(listingId, includeDetails: false, cancellationToken);
        await _boardManager.WithdrawAsync(listing, CurrentUser.GetId(), cancellationToken);
    }

    /// <summary>The head coach's view, with each applicant's photo and, when shared, their overall card.</summary>
    [Authorize(BoardPermissions.Manage)]
    public async Task<ListResultDto<BoardApplicationDto>> GetListAsync(Guid listingId, CancellationToken cancellationToken = default)
    {
        var listing = await _listingRepository.GetAsync(listingId, includeDetails: false, cancellationToken);
        var team = await _teamRepository.GetAsync(listing.TeamId, includeDetails: true, cancellationToken);
        _boardManager.EnsureCanManage(listing, team, CurrentUser.GetId());

        var applications = await _applicationRepository.GetListByListingAsync(listing.Id, cancellationToken);
        var photoUrls = await _photoUrlProvider.GetUrlsAsync(applications.Select(a => a.ApplicantUserId), cancellationToken);

        var items = new List<BoardApplicationDto>();
        foreach (var application in applications)
        {
            items.Add(_boardMapper.ToDto(
                application,
                photoUrls.GetValueOrDefault(application.ApplicantUserId),
                await GetSharedCardAsync(application, cancellationToken)));
        }

        return new ListResultDto<BoardApplicationDto>(items);
    }

    [Authorize(BoardPermissions.Manage)]
    public async Task<BoardApplicationDto> DecideAsync(
        Guid applicationId,
        BoardDecisionDto input,
        CancellationToken cancellationToken = default
    )
    {
        var application = await _applicationRepository.GetAsync(applicationId, includeDetails: false, cancellationToken);
        var listing = await _listingRepository.GetAsync(application.ListingId, includeDetails: false, cancellationToken);
        var team = await _teamRepository.GetAsync(listing.TeamId, includeDetails: true, cancellationToken);

        _boardManager.Decide(application, listing, team, CurrentUser.GetId(), input.Accepted);
        await _applicationRepository.UpdateAsync(application, autoSave: true, cancellationToken);

        var photoUrls = await _photoUrlProvider.GetUrlsAsync([application.ApplicantUserId], cancellationToken);
        return _boardMapper.ToDto(
            application,
            photoUrls.GetValueOrDefault(application.ApplicantUserId),
            await GetSharedCardAsync(application, cancellationToken));
    }

    [Authorize(BoardPermissions.Default)]
    public async Task<PagedResultDto<BoardListingDto>> GetMineAsync(
        PagedResultRequestDto input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var totalCount = await _applicationRepository.GetCountByApplicantAsync(userId, cancellationToken);
        var applications = await _applicationRepository.GetPagedListByApplicantAsync(
            userId,
            input.SkipCount,
            input.MaxResultCount,
            cancellationToken
        );

        var listingIds = applications.Select(a => a.ListingId).ToList();
        var listings = (await _listingRepository.GetListAsync(l => listingIds.Contains(l.Id), cancellationToken: cancellationToken))
            .ToDictionary(l => l.Id);
        var ordered = applications
            .Where(a => listings.ContainsKey(a.ListingId))
            .Select(a => listings[a.ListingId])
            .ToList();

        return new PagedResultDto<BoardListingDto>(
            totalCount,
            await _listingDtoBuilder.BuildListAsync(ordered, userId, cancellationToken));
    }

    private async Task<PlayerCardDto?> GetSharedCardAsync(BoardApplication application, CancellationToken cancellationToken)
    {
        return application.SharesPlayerCard
            ? await _cardProvider.GetAsync(application.ApplicantUserId, application.DisplayName, includeTeams: false, cancellationToken)
            : null;
    }
}
