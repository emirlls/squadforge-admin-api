using System;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Entities.Board;
using SquadForge.Entities.Teams;
using SquadForge.Models.Board;
using SquadForge.Repositories.Board;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Services;

namespace SquadForge.Managers.Board;

/// <summary>Rules of the open board that span the team, its listings and the applications.</summary>
public class BoardManager : DomainService
{
    private readonly IBoardApplicationRepository _applicationRepository;

    public BoardManager(IBoardApplicationRepository applicationRepository)
    {
        _applicationRepository = applicationRepository;
    }

    /// <summary>The head coach publishes a listing in the team's city, so the team needs one.</summary>
    public BoardListing Publish(Team team, Guid requestedByUserId, BoardListingModel model)
    {
        team.EnsureIsHeadCoach(requestedByUserId);
        var cityCode = team.CityCode ?? throw new BusinessException(ExceptionCodes.Board.TeamCityRequired);
        EnsureValidStartTime(model.StartsAt);

        return new BoardListing(GuidGenerator.Create(), team.Id, cityCode, model, Clock.Now, team.TenantId);
    }

    public void EnsureCanManage(BoardListing listing, Team team, Guid userId)
    {
        EnsureBelongsTo(listing, team);
        team.EnsureIsHeadCoach(userId);
    }

    /// <summary>Applies to an open listing of another team, or updates the application while it is undecided.</summary>
    public async Task<BoardApplication> ApplyAsync(
        BoardListing listing,
        Team team,
        Guid applicantUserId,
        string displayName,
        BoardApplicationModel model,
        CancellationToken cancellationToken = default
    )
    {
        EnsureBelongsTo(listing, team);
        listing.EnsureOpenAt(Clock.Now);
        if (team.IsMember(applicantUserId))
        {
            throw new BusinessException(ExceptionCodes.Board.OwnTeamListing);
        }

        var application = await _applicationRepository.FindByApplicantAsync(listing.Id, applicantUserId, cancellationToken);
        if (application is null)
        {
            application = new BoardApplication(GuidGenerator.Create(), listing, applicantUserId, displayName, model, listing.TenantId);
            return await _applicationRepository.InsertAsync(application, autoSave: true, cancellationToken);
        }

        application.Update(displayName, model);
        return await _applicationRepository.UpdateAsync(application, autoSave: true, cancellationToken);
    }

    /// <summary>Takes back an undecided application; a decided one stays as the coach's record.</summary>
    public async Task WithdrawAsync(BoardListing listing, Guid applicantUserId, CancellationToken cancellationToken = default)
    {
        var application = await _applicationRepository.FindByApplicantAsync(listing.Id, applicantUserId, cancellationToken);
        if (application is null)
        {
            return;
        }

        application.EnsureIsPending();
        await _applicationRepository.DeleteAsync(application, autoSave: true, cancellationToken);
    }

    public void Decide(BoardApplication application, BoardListing listing, Team team, Guid userId, bool accepted)
    {
        EnsureCanManage(listing, team, userId);
        if (application.ListingId != listing.Id)
        {
            throw new EntityNotFoundException(typeof(BoardApplication), application.Id);
        }

        application.Decide(accepted, listing.Title, Clock.Now);
    }

    private void EnsureValidStartTime(DateTime? startsAt)
    {
        var now = Clock.Now;
        if (startsAt.HasValue && (startsAt <= now || startsAt > now.AddDays(BoardConstants.MaxDaysAhead)))
        {
            throw new BusinessException(ExceptionCodes.Board.InvalidStartTime)
                .WithData("MaxDays", BoardConstants.MaxDaysAhead);
        }
    }

    private static void EnsureBelongsTo(BoardListing listing, Team team)
    {
        if (listing.TeamId != team.Id)
        {
            throw new EntityNotFoundException(typeof(BoardListing), listing.Id);
        }
    }
}
