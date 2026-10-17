using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SquadForge.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;

namespace SquadForge.Data;

/// <summary>
/// Applies pending EF Core migrations and seeds the admin user, roles, permissions and OAuth clients.
/// Runs at startup when <c>Database:MigrateOnStartup</c> is true; production pipelines can run it as a job instead.
/// The schema is migrated before the ABP application initializes (its background definition stores query
/// the database right away), the data is seeded after it.
/// </summary>
public class SquadForgeDatabaseMigrator : ITransientDependency
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<SquadForgeDatabaseMigrator> _logger;

    public SquadForgeDatabaseMigrator(
        IServiceScopeFactory serviceScopeFactory,
        IConfiguration configuration,
        ILogger<SquadForgeDatabaseMigrator> logger
    )
    {
        _serviceScopeFactory = serviceScopeFactory;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task MigrateSchemaAsync()
    {
        using var scope = _serviceScopeFactory.CreateScope();

        _logger.LogInformation("Applying database migrations...");
        await scope.ServiceProvider.GetRequiredService<SquadForgeHttpApiHostDbContext>().Database.MigrateAsync();
    }

    public async Task SeedAsync()
    {
        using var scope = _serviceScopeFactory.CreateScope();

        _logger.LogInformation("Seeding initial data...");
        await scope.ServiceProvider.GetRequiredService<IDataSeeder>().SeedAsync(
            new DataSeedContext()
                .WithProperty(IdentityDataSeedContributor.AdminEmailPropertyName,
                    _configuration["Seed:AdminEmail"] ?? IdentityDataSeedContributor.AdminEmailDefaultValue)
                .WithProperty(IdentityDataSeedContributor.AdminPasswordPropertyName,
                    _configuration["Seed:AdminPassword"] ?? IdentityDataSeedContributor.AdminPasswordDefaultValue)
        );

        _logger.LogInformation("Database is ready.");
    }
}
