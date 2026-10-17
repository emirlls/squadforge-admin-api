using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Polls;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Polls;

public class PollAnswerConfiguration : IEntityTypeConfiguration<PollAnswer>
{
    public void Configure(EntityTypeBuilder<PollAnswer> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.PollAnswers, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(a => new { a.BallotId, a.QuestionId, a.CandidateMemberId });
    }
}
