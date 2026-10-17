using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Lineups;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Lineups;

public class LineupConfiguration : IEntityTypeConfiguration<Lineup>
{
    public void Configure(EntityTypeBuilder<Lineup> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.Lineups, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(l => l.Name).IsRequired().HasMaxLength(LineupConstants.NameMaxLength);
        builder.Property(l => l.FormationCode).IsRequired().HasMaxLength(LineupConstants.FormationCodeMaxLength);
        builder.Property(l => l.Notes).HasMaxLength(LineupConstants.NotesMaxLength);

        builder.HasMany(l => l.Slots)
            .WithOne()
            .HasForeignKey(s => s.LineupId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(l => l.Slots).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(l => l.Substitutes)
            .WithOne()
            .HasForeignKey(s => s.LineupId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(l => l.Substitutes).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(l => l.TeamId);
    }
}
