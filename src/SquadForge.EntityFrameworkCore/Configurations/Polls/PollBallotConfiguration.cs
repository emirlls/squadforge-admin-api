using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Polls;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Polls;

public class PollBallotConfiguration : IEntityTypeConfiguration<PollBallot>
{
    public void Configure(EntityTypeBuilder<PollBallot> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.PollBallots, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.HasMany(b => b.Answers)
            .WithOne()
            .HasForeignKey(a => a.BallotId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(b => b.Answers).UsePropertyAccessMode(PropertyAccessMode.Field);

        // One ballot per voter per poll; re-voting updates the existing ballot.
        builder.HasIndex(b => new { b.PollId, b.VoterUserId }).IsUnique();
    }
}
