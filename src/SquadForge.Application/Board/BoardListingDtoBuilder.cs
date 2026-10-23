using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.Board;
using SquadForge.Entities.Board;
using SquadForge.Entities.Teams;
using SquadForge.Models.Board;
using SquadForge.Profiles.Board;
using SquadForge.Repositories.Board;
using SquadForge.Repositories.Teams;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Timing;

namespace SquadForge.Board;

/// <summary>
/// Listings as the current user sees them: with the team's badge, their own application and, on the listings they
/// manage, the application counts. Loads what it needs in a few queries for the whole page.
/// </summary>
public class BoardListingDtoBuilder : ITransientDependency
{
    private readonly ITeamRepository _teamRepository;
    private readonly IBoardApplicationRepository _applicationRepository;
    private readonly BoardMapper _boardMapper;
    private readonly IDataFilter _dataFilter;
    private readonly IClock _clock;

    public BoardListingDtoBuilder(
        ITeamRepository teamRepository,
        IBoardApplicationRepository applicationRepository,
        BoardMapper boardMapper,
        IDataFilter dataFilter,
        IClock clock)
    {
        _teamRepository = teamRepository;
        _applicationRepository = applicationRepository;
        _boardMapper = boardMapper;
        _dataFilter = dataFilter;
        _clock = clock;
    }

    public async Task<BoardListingDto> BuildAsync(BoardListing listing, Guid currentUserId, CancellationToken cancellationToken = default)
    {
        return (await BuildListAsync([listing], currentUserId, cancellationToken)).Single();
    }

    /// <remarks>Teams deleted since are still shown, so the history of a player's applications stays readable.</remarks>
    public async Task<List<BoardListingDto>> BuildListAsync(
        IReadOnlyCollection<BoardListing> listings,
        Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        var listingIds = listings.Select(l => l.Id).ToList();
        var teams = await GetTeamsAsync(listings.Select(l => l.TeamId).Distinct(), cancellationToken);
        var myApplications = (await _applicationRepository.GetListByApplicantAsync(currentUserId, listingIds, cancellationToken))
            .ToDictionary(a => a.ListingId);

        var managedIds = listings.Where(l => teams[l.TeamId].HeadCoachUserId == currentUserId).Select(l => l.Id).ToList();
        var counts = managedIds.Count == 0
            ? new Dictionary<Guid, ListingApplicationCount>()
            : (await _applicationRepository.GetCountsByListingsAsync(managedIds, cancellationToken)).ToDictionary(c => c.ListingId);

        var now = _clock.Now;
        return listings
            .Select(listing => _boardMapper.ToDto(
                listing,
                teams[listing.TeamId],
                myApplications.GetValueOrDefault(listing.Id),
                counts.GetValueOrDefault(listing.Id),
                managedIds.Contains(listing.Id),
                now))
            .ToList();
    }

    private async Task<Dictionary<Guid, Team>> GetTeamsAsync(IEnumerable<Guid> teamIds, CancellationToken cancellationToken)
    {
        using (_dataFilter.Disable<ISoftDelete>())
        {
            return (await _teamRepository.GetListByIdsAsync(teamIds, includeDetails: false, cancellationToken)).ToDictionary(t => t.Id);
        }
    }
}
