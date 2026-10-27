using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SquadForge.Repositories.Teams;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Linq;
using Volo.Abp.Timing;
using Volo.Abp.Uow;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace SquadForge.Account;

/// <summary>
/// Deletes sign-ups that were never used: the address was not confirmed within the retention period, the account
/// never signed in and it belongs to no team. Bot registrations disappear this way, while a real user who changed
/// their address and has not confirmed the new one yet is kept, since they have signed in before.
/// </summary>
public class UnconfirmedUserCleaner : ITransientDependency
{
    private readonly IRepository<IdentityUser, Guid> _userRepository;
    private readonly IIdentitySecurityLogRepository _securityLogRepository;
    private readonly ITeamRepository _teamRepository;
    private readonly IAsyncQueryableExecuter _asyncExecuter;
    private readonly IUnitOfWorkManager _unitOfWorkManager;
    private readonly IClock _clock;
    private readonly UnconfirmedUserCleanupOptions _options;
    private readonly ILogger<UnconfirmedUserCleaner> _logger;

    public UnconfirmedUserCleaner(
        IRepository<IdentityUser, Guid> userRepository,
        IIdentitySecurityLogRepository securityLogRepository,
        ITeamRepository teamRepository,
        IAsyncQueryableExecuter asyncExecuter,
        IUnitOfWorkManager unitOfWorkManager,
        IClock clock,
        IOptions<UnconfirmedUserCleanupOptions> options,
        ILogger<UnconfirmedUserCleaner> logger)
    {
        _userRepository = userRepository;
        _securityLogRepository = securityLogRepository;
        _teamRepository = teamRepository;
        _asyncExecuter = asyncExecuter;
        _unitOfWorkManager = unitOfWorkManager;
        _clock = clock;
        _options = options.Value;
        _logger = logger;
    }

    /// <returns>How many accounts were deleted.</returns>
    public async Task<int> CleanAsync(CancellationToken cancellationToken = default)
    {
        var removed = 0;
        foreach (var userId in await GetCandidateIdsAsync(cancellationToken))
        {
            try
            {
                using var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);

                var user = await _userRepository.FindAsync(userId, includeDetails: false, cancellationToken);
                if (user is { EmailConfirmed: false } && await IsUnusedAsync(user, cancellationToken))
                {
                    await _userRepository.HardDeleteAsync(user, autoSave: true, cancellationToken);
                    removed++;
                }

                await unitOfWork.CompleteAsync(cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                _logger.LogError(exception, "Unconfirmed account {UserId} could not be removed.", userId);
            }
        }

        if (removed > 0)
        {
            _logger.LogInformation("Removed {Count} accounts that were not confirmed within {Days} days.", removed, _options.RetentionDays);
        }

        return removed;
    }

    private async Task<List<Guid>> GetCandidateIdsAsync(CancellationToken cancellationToken)
    {
        var cutoff = _clock.Now.AddDays(-_options.RetentionDays);
        using var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true);

        var query = (await _userRepository.GetQueryableAsync())
            .Where(u => !u.EmailConfirmed && u.CreationTime < cutoff)
            .OrderBy(u => u.CreationTime)
            .Select(u => u.Id)
            .Take(_options.BatchSize);
        var ids = await _asyncExecuter.ToListAsync(query, cancellationToken);

        await unitOfWork.CompleteAsync(cancellationToken);
        return ids;
    }

    private async Task<bool> IsUnusedAsync(IdentityUser user, CancellationToken cancellationToken)
    {
        var signIns = await _securityLogRepository.GetCountAsync(
            action: IdentitySecurityLogActionConsts.LoginSucceeded,
            userId: user.Id,
            cancellationToken: cancellationToken);

        return signIns == 0
               && (await _teamRepository.GetListByMemberUserIdAsync(user.Id, includeDetails: false, cancellationToken)).Count == 0;
    }
}
