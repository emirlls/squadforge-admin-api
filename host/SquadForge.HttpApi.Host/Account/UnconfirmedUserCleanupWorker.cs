using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.DistributedLocking;
using Volo.Abp.Threading;

namespace SquadForge.Account;

/// <summary>
/// Runs <see cref="UnconfirmedUserCleaner"/> periodically. A distributed lock (Redis in production) makes sure only
/// one instance does the work when the API is scaled out.
/// </summary>
public class UnconfirmedUserCleanupWorker : AsyncPeriodicBackgroundWorkerBase
{
    private const string LockName = "SquadForge:UnconfirmedUserCleanupWorker";

    public UnconfirmedUserCleanupWorker(
        AbpAsyncTimer timer,
        IServiceScopeFactory serviceScopeFactory,
        IOptions<UnconfirmedUserCleanupOptions> options)
        : base(timer, serviceScopeFactory)
    {
        Timer.Period = options.Value.IntervalMinutes * 60_000;
    }

    protected override async Task DoWorkAsync(PeriodicBackgroundWorkerContext workerContext)
    {
        var services = workerContext.ServiceProvider;

        await using var handle = await services.GetRequiredService<IAbpDistributedLock>().TryAcquireAsync(LockName);
        if (handle is null)
        {
            return;
        }

        await services.GetRequiredService<UnconfirmedUserCleaner>().CleanAsync(workerContext.CancellationToken);
    }
}
