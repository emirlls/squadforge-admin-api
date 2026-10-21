using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Polls;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Polls;

public class PollConfiguration : IEntityTypeConfiguration<Poll>
{
    public void Configure(EntityTypeBuilder<Poll> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.Polls, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(p => p.Title).IsRequired().HasMaxLength(PollConstants.TitleMaxLength);
        builder.Property(p => p.Description).HasMaxLength(PollConstants.DescriptionMaxLength);

        builder.HasMany(p => p.Questions)
            .WithOne()
            .HasForeignKey(q => q.PollId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(p => p.Questions).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(p => p.Candidates)
            .WithOne()
            .HasForeignKey(c => c.PollId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(p => p.Candidates).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(p => p.Results)
            .WithOne()
            .HasForeignKey(r => r.PollId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(p => p.Results).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(p => new { p.TeamId, p.Status });
        builder.HasIndex(p => new { p.Status, p.ClosesAt });
        builder.HasIndex(p => p.MatchId);
    }
}
