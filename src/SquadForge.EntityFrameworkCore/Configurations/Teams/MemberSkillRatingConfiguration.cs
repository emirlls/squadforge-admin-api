using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Teams;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Teams;

public class MemberSkillRatingConfiguration : IEntityTypeConfiguration<MemberSkillRating>
{
    public void Configure(EntityTypeBuilder<MemberSkillRating> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.MemberSkillRatings, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(r => new { r.TeamMemberId, r.Attribute });
        builder.Property(r => r.Value).HasPrecision(SkillRatingConstants.ValuePrecision, SkillRatingConstants.ValueScale);
    }
}
