using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Teams;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Teams;

public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
{
    public void Configure(EntityTypeBuilder<TeamMember> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.TeamMembers, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(m => m.DisplayName).IsRequired().HasMaxLength(TeamConstants.DisplayNameMaxLength);

        builder.HasMany(m => m.SkillRatings)
            .WithOne()
            .HasForeignKey(r => r.TeamMemberId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(m => m.SkillRatings).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(m => new { m.TeamId, m.UserId }).IsUnique();
        builder.HasIndex(m => m.UserId);
    }
}
