using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.AttendancePolls;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.AttendancePolls;

public class AttendanceResponseConfiguration : IEntityTypeConfiguration<AttendanceResponse>
{
    public void Configure(EntityTypeBuilder<AttendanceResponse> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.AttendanceResponses, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        // One answer per member per poll; answering again updates it.
        builder.HasIndex(r => new { r.PollId, r.TeamMemberId }).IsUnique();
    }
}
