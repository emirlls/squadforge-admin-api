using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SquadForge.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.Uow;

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
        await ConfirmAdminEmailAsync(scope.ServiceProvider);

        _logger.LogInformation("Database is ready.");
    }

    /// <summary>
    /// Sign-in requires a confirmed e-mail address, and the seeded admin has no inbox to confirm one from;
    /// without this a fresh database would lock its only administrator out.
    /// </summary>
    private static async Task ConfirmAdminEmailAsync(IServiceProvider services)
    {
        using var uow = services.GetRequiredService<IUnitOfWorkManager>().Begin(requiresNew: true);
        var userManager = services.GetRequiredService<IdentityUserManager>();

        var admin = await userManager.FindByNameAsync(IdentityDataSeedContributor.AdminUserNameDefaultValue);
        if (admin is { EmailConfirmed: false })
        {
            admin.SetEmailConfirmed(true);
            (await userManager.UpdateAsync(admin)).CheckErrors();
        }

        await uow.CompleteAsync();
    }
}
