using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.PlayerProfiles;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.PlayerProfiles;

public class PlayerProfileConfiguration : IEntityTypeConfiguration<PlayerProfile>
{
    public void Configure(EntityTypeBuilder<PlayerProfile> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.PlayerProfiles, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.HasIndex(p => p.UserId).IsUnique();
    }
}
