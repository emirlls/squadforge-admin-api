using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Lineups;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Lineups;

public class LineupSlotConfiguration : IEntityTypeConfiguration<LineupSlot>
{
    public void Configure(EntityTypeBuilder<LineupSlot> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.LineupSlots, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(s => new { s.LineupId, s.SlotIndex });
        builder.HasIndex(s => s.TeamMemberId);
    }
}
