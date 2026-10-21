using Microsoft.EntityFrameworkCore;
using SquadForge.Extensions;
using Volo.Abp;

namespace SquadForge.EntityFrameworkCore;

public static class SquadForgeDbContextModelCreatingExtensions
{
    /// <summary>
    /// Maps the module's entities. Call it from any DbContext that hosts the module (the module's own
    /// context, a host's migrations context ...) to get an identical model everywhere.
    /// </summary>
    public static void ConfigureSquadForge(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.ApplyConfigurationsFromAssembly(typeof(SquadForgeDbContext).Assembly);
        builder.ApplySnakeCaseNaming(SquadForgeDbProperties.DbSchema);
    }
}
