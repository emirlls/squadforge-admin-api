using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SquadForge.Managers.Polls;
using SquadForge.Repositories.Polls;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.DistributedLocking;
using Volo.Abp.Threading;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace SquadForge.Workers;

/// <summary>
/// Closes polls whose deadline has passed and publishes their results. A distributed lock (Redis in
/// production) makes sure only one instance does the work when the API is scaled out.
/// </summary>
public class PollClosingWorker : AsyncPeriodicBackgroundWorkerBase
{
    private const int PeriodMilliseconds = 60_000;
    private const int BatchSize = 50;
    private const string LockName = "SquadForge:PollClosingWorker";

    public PollClosingWorker(AbpAsyncTimer timer, IServiceScopeFactory serviceScopeFactory)
        : base(timer, serviceScopeFactory)
    {
        Timer.Period = PeriodMilliseconds;
    }

    protected override async Task DoWorkAsync(PeriodicBackgroundWorkerContext workerContext)
    {
        var services = workerContext.ServiceProvider;

        await using var handle = await services.GetRequiredService<IAbpDistributedLock>().TryAcquireAsync(LockName);
        if (handle is null)
        {
            return;
        }

        var pollRepository = services.GetRequiredService<IPollRepository>();
        var pollManager = services.GetRequiredService<PollManager>();
        var unitOfWorkManager = services.GetRequiredService<IUnitOfWorkManager>();
        var clock = services.GetRequiredService<IClock>();

        var duePollIds = await pollRepository.GetDueIdsAsync(clock.Now, BatchSize);
        foreach (var pollId in duePollIds)
        {
            try
            {
                using var unitOfWork = unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);

                var poll = await pollRepository.GetAsync(pollId, includeDetails: true);
                if (poll.IsDue(clock.Now))
                {
                    await pollManager.CloseAsync(poll);
                    await pollRepository.UpdateAsync(poll);
                }

                await unitOfWork.CompleteAsync();
            }
            catch (Exception exception)
            {
                Logger.LogError(exception, "Poll {PollId} could not be closed automatically.", pollId);
            }
        }
    }
}
