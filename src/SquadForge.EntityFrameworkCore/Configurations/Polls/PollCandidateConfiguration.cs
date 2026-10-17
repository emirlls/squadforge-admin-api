using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Polls;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Polls;

public class PollCandidateConfiguration : IEntityTypeConfiguration<PollCandidate>
{
    public void Configure(EntityTypeBuilder<PollCandidate> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.PollCandidates, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(c => new { c.PollId, c.TeamMemberId });
    }
}
