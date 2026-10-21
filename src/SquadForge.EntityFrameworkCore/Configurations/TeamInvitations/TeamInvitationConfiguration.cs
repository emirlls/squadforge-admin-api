using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.TeamInvitations;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.TeamInvitations;

public class TeamInvitationConfiguration : IEntityTypeConfiguration<TeamInvitation>
{
    public void Configure(EntityTypeBuilder<TeamInvitation> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.TeamInvitations, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(i => i.Token).IsRequired().HasMaxLength(TeamInvitationConstants.TokenMaxLength);

        builder.HasIndex(i => i.Token).IsUnique();
        builder.HasIndex(i => i.TeamId);
    }
}
