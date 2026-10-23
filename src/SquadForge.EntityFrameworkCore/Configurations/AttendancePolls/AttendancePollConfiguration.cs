using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.AttendancePolls;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.AttendancePolls;

public class AttendancePollConfiguration : IEntityTypeConfiguration<AttendancePoll>
{
    public void Configure(EntityTypeBuilder<AttendancePoll> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.AttendancePolls, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(p => p.Title).IsRequired().HasMaxLength(AttendancePollConstants.TitleMaxLength);
        builder.Property(p => p.Description).HasMaxLength(AttendancePollConstants.DescriptionMaxLength);
        builder.Ignore(p => p.IsCancelled);

        builder.HasMany(p => p.Invitees)
            .WithOne()
            .HasForeignKey(i => i.PollId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(p => p.Invitees).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(p => new { p.TeamId, p.StartsAt });
        builder.HasIndex(p => p.MatchId);
    }
}
