using System;
using SquadForge.Dtos.Board;
using SquadForge.Dtos.PlayerCards;
using SquadForge.Entities.Board;
using SquadForge.Entities.Teams;
using SquadForge.Models.Board;
using SquadForge.Profiles.Teams;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Profiles.Board;

/// <summary>Application details reach the listing's head coach and the applicant only; counts the coach only.</summary>
public class BoardMapper : ITransientDependency
{
    private readonly TeamMapper _teamMapper;

    public BoardMapper(TeamMapper teamMapper)
    {
        _teamMapper = teamMapper;
    }

    public BoardListingDto ToDto(
        BoardListing listing,
        Team team,
        BoardApplication? myApplication,
        ListingApplicationCount? applicationCount,
        bool canManage,
        DateTime now)
    {
        return new BoardListingDto(
            listing.Id,
            _teamMapper.ToMatchTeamDto(team),
            listing.CityCode,
            listing.Title,
            listing.Description,
            listing.Location,
            listing.StartsAt,
            listing.PlayersNeeded,
            listing.WantedLine,
            listing.ExpiresAt,
            listing.IsOpenAt(now),
            canManage,
            myApplication is null ? null : ToOwnDto(myApplication),
            canManage ? applicationCount?.Total ?? 0 : null,
            canManage ? applicationCount?.Pending ?? 0 : null,
            listing.CreationTime
        );
    }

    public BoardApplicationDto ToDto(BoardApplication application, string? photoUrl, PlayerCardDto? playerCard)
    {
        return new BoardApplicationDto(
            application.Id,
            application.ListingId,
            application.ApplicantUserId,
            application.DisplayName,
            photoUrl,
            application.Age,
            application.Position,
            application.Message,
            application.ContactPhone,
            application.Status,
            application.CreationTime,
            application.DecidedAt,
            playerCard
        );
    }

    private static OwnBoardApplicationDto ToOwnDto(BoardApplication application)
    {
        return new OwnBoardApplicationDto(
            application.Id,
            application.Age,
            application.Position,
            application.Message,
            application.ContactPhone,
            application.SharesPlayerCard,
            application.Status,
            application.CreationTime,
            application.DecidedAt
        );
    }
}
