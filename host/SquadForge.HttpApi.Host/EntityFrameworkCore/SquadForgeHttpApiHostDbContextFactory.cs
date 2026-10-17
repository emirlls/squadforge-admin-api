using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace SquadForge.EntityFrameworkCore;

/// <summary>Used by <c>dotnet ef</c> to create migrations; not used at runtime.</summary>
public class SquadForgeHttpApiHostDbContextFactory : IDesignTimeDbContextFactory<SquadForgeHttpApiHostDbContext>
{
    public SquadForgeHttpApiHostDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();

        var builder = new DbContextOptionsBuilder<SquadForgeHttpApiHostDbContext>()
            .UseNpgsql(configuration.GetConnectionString("Default"));

        return new SquadForgeHttpApiHostDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

        return new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
    }
}
