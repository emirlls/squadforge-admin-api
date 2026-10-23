using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.PlayerCards;
using SquadForge.Links;
using SquadForge.Profiles.PlayerCards;
using SquadForge.Ratings;
using SquadForge.Repositories.Teams;
using Volo.Abp.DependencyInjection;

namespace SquadForge.PlayerCards;

/// <summary>A player's overall card from all their team memberships, for their profile and their applications.</summary>
public class PlayerCardProvider : ITransientDependency
{
    private readonly ITeamRepository _teamRepository;
    private readonly PlayerCardCombiner _cardCombiner;
    private readonly PlayerCardMapper _cardMapper;
    private readonly IProfilePhotoUrlProvider _photoUrlProvider;

    public PlayerCardProvider(
        ITeamRepository teamRepository,
        PlayerCardCombiner cardCombiner,
        PlayerCardMapper cardMapper,
        IProfilePhotoUrlProvider photoUrlProvider)
    {
        _teamRepository = teamRepository;
        _cardCombiner = cardCombiner;
        _cardMapper = cardMapper;
        _photoUrlProvider = photoUrlProvider;
    }

    /// <param name="includeTeams">List the teams the ratings come from; only for the player themselves.</param>
    public async Task<PlayerCardDto> GetAsync(
        Guid userId,
        string displayName,
        bool includeTeams,
        CancellationToken cancellationToken = default)
    {
        var memberships = (await _teamRepository.GetListByMemberUserIdAsync(userId, includeDetails: true, cancellationToken))
            .Select(team => (Team: team, Member: team.GetMemberByUserId(userId)))
            .ToList();
        var card = _cardCombiner.Combine(memberships.Select(m => m.Member).ToList());
        var photoUrls = await _photoUrlProvider.GetUrlsAsync([userId], cancellationToken);

        return _cardMapper.ToDto(
            card,
            displayName,
            photoUrls.GetValueOrDefault(userId),
            includeTeams ? memberships.Select(m => _cardMapper.ToTeamDto(m.Team, m.Member)).ToList() : []
        );
    }
}
