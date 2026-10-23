using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.Board;
using SquadForge.Enums;
using SquadForge.EntityFrameworkCore;
using SquadForge.Models.Board;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.Repositories.Board;

public class EfCoreBoardApplicationRepository
    : EfCoreRepository<ISquadForgeDbContext, BoardApplication, Guid>, IBoardApplicationRepository
{
    public EfCoreBoardApplicationRepository(IDbContextProvider<ISquadForgeDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<BoardApplication?> FindByApplicantAsync(
        Guid listingId,
        Guid applicantUserId,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(a => a.ListingId == listingId && a.ApplicantUserId == applicantUserId,
                GetCancellationToken(cancellationToken));
    }

    public async Task<List<BoardApplication>> GetListByApplicantAsync(
        Guid applicantUserId,
        IEnumerable<Guid> listingIds,
        CancellationToken cancellationToken = default
    )
    {
        var ids = listingIds.ToList();
        return await (await GetQueryableAsync())
            .Where(a => a.ApplicantUserId == applicantUserId && ids.Contains(a.ListingId))
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<BoardApplication>> GetPagedListByApplicantAsync(
        Guid applicantUserId,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .Where(a => a.ApplicantUserId == applicantUserId)
            .OrderByDescending(a => a.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCountByApplicantAsync(Guid applicantUserId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .LongCountAsync(a => a.ApplicantUserId == applicantUserId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<BoardApplication>> GetListByListingAsync(Guid listingId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(a => a.ListingId == listingId)
            .OrderBy(a => a.Status != BoardApplicationStatus.Pending)
            .ThenBy(a => a.CreationTime)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<ListingApplicationCount>> GetCountsByListingsAsync(
        IEnumerable<Guid> listingIds,
        CancellationToken cancellationToken = default
    )
    {
        var ids = listingIds.ToList();
        return await (await GetQueryableAsync())
            .Where(a => ids.Contains(a.ListingId))
            .GroupBy(a => a.ListingId)
            .Select(g => new ListingApplicationCount(
                g.Key,
                g.Count(),
                g.Count(a => a.Status == BoardApplicationStatus.Pending)))
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
