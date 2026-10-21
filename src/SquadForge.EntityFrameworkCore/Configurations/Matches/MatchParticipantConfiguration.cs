using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Matches;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Matches;

public class MatchParticipantConfiguration : IEntityTypeConfiguration<MatchParticipant>
{
    public void Configure(EntityTypeBuilder<MatchParticipant> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.MatchParticipants, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(p => new { p.MatchId, p.TeamMemberId });
        builder.Property(p => p.DisplayName).IsRequired().HasMaxLength(TeamConstants.DisplayNameMaxLength);

        builder.HasIndex(p => p.TeamMemberId);
        builder.HasIndex(p => p.UserId);
    }
}
