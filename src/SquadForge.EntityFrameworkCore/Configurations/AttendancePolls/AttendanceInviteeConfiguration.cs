using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.AttendancePolls;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.AttendancePolls;

public class AttendanceInviteeConfiguration : IEntityTypeConfiguration<AttendanceInvitee>
{
    public void Configure(EntityTypeBuilder<AttendanceInvitee> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.AttendanceInvitees, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(i => new { i.PollId, i.TeamMemberId });
    }
}
