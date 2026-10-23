using System;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SquadForge.Blobs;
using SquadForge.EntityFrameworkCore;
using SquadForge.Settings;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.BlobStoring;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Sqlite;
using Volo.Abp.Modularity;
using Volo.Abp.Settings;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace SquadForge;

/// <summary>
/// The real application and EF Core layers on an in-memory SQLite database. Distributed events run
/// in-process, so event handlers (lineup cleanup, cache invalidation ...) are exercised as well.
/// </summary>
[DependsOn(
    typeof(SquadForgeApplicationModule),
    typeof(SquadForgeEntityFrameworkCoreModule),
    typeof(SquadForgeTestBaseModule),
    typeof(AbpEntityFrameworkCoreSqliteModule)
)]
public class SquadForgeApplicationTestModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpClockOptions>(options => options.Kind = DateTimeKind.Utc);
        Configure<AbpBackgroundWorkerOptions>(options => options.IsEnabled = false);
        Configure<AbpBlobStoringOptions>(options =>
        {
            options.Containers.ConfigureDefault(container => container.ProviderType = typeof(InMemoryBlobProvider));
        });

        context.Services.AddAlwaysDisableUnitOfWorkTransaction();

        context.Services.AddSingleton<InMemorySettingStore>();
        context.Services.Replace(ServiceDescriptor.Singleton<ISettingStore>(provider => provider.GetRequiredService<InMemorySettingStore>()));

        var connection = CreateDatabaseAndGetConnection();
        Configure<AbpDbContextOptions>(options =>
        {
            options.Configure(configurationContext => configurationContext.DbContextOptions.UseSqlite(connection));
        });
    }

    private static SqliteConnection CreateDatabaseAndGetConnection()
    {
        var connection = new AbpUnitTestSqliteConnection("Data Source=:memory:");
        connection.Open();

        new SquadForgeDbContext(new DbContextOptionsBuilder<SquadForgeDbContext>().UseSqlite(connection).Options)
            .GetService<IRelationalDatabaseCreator>()
            .CreateTables();

        return connection;
    }
}
