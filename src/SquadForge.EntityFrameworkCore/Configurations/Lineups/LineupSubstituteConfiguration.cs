using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Lineups;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Lineups;

public class LineupSubstituteConfiguration : IEntityTypeConfiguration<LineupSubstitute>
{
    public void Configure(EntityTypeBuilder<LineupSubstitute> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.LineupSubstitutes, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(s => new { s.LineupId, s.TeamMemberId });
        builder.HasIndex(s => s.TeamMemberId);
    }
}
