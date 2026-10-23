using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.Board;
using SquadForge.Models.Board;
using Volo.Abp.Domain.Repositories;

namespace SquadForge.Repositories.Board;

public interface IBoardApplicationRepository : IRepository<BoardApplication, Guid>
{
    Task<BoardApplication?> FindByApplicantAsync(
        Guid listingId,
        Guid applicantUserId,
        CancellationToken cancellationToken = default
    );

    /// <summary>The applicant's applications to the given listings.</summary>
    Task<List<BoardApplication>> GetListByApplicantAsync(
        Guid applicantUserId,
        IEnumerable<Guid> listingIds,
        CancellationToken cancellationToken = default
    );

    /// <summary>All of the applicant's applications, latest first.</summary>
    Task<List<BoardApplication>> GetPagedListByApplicantAsync(
        Guid applicantUserId,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        CancellationToken cancellationToken = default
    );

    Task<long> GetCountByApplicantAsync(Guid applicantUserId, CancellationToken cancellationToken = default);

    /// <summary>Applications to the listing, pending ones first, then oldest first.</summary>
    Task<List<BoardApplication>> GetListByListingAsync(Guid listingId, CancellationToken cancellationToken = default);

    Task<List<ListingApplicationCount>> GetCountsByListingsAsync(
        IEnumerable<Guid> listingIds,
        CancellationToken cancellationToken = default
    );
}
