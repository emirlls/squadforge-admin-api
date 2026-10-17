using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Teams;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Teams;

public class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.Teams, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(t => t.Name).IsRequired().HasMaxLength(TeamConstants.NameMaxLength);
        builder.Property(t => t.ShortName).HasMaxLength(TeamConstants.ShortNameMaxLength);
        builder.Property(t => t.Description).HasMaxLength(TeamConstants.DescriptionMaxLength);
        builder.Property(t => t.HomeGround).HasMaxLength(TeamConstants.HomeGroundMaxLength);
        builder.Property(t => t.PrimaryColor).HasMaxLength(TeamConstants.ColorMaxLength);
        builder.Property(t => t.SecondaryColor).HasMaxLength(TeamConstants.ColorMaxLength);
        builder.Property(t => t.LogoBlobName).HasMaxLength(TeamConstants.LogoBlobNameMaxLength);

        builder.HasMany(t => t.Members)
            .WithOne()
            .HasForeignKey(m => m.TeamId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(t => t.Members).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(t => t.HeadCoachUserId);
    }
}
