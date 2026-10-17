using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Polls;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Polls;

public class PollQuestionResultConfiguration : IEntityTypeConfiguration<PollQuestionResult>
{
    public void Configure(EntityTypeBuilder<PollQuestionResult> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.PollQuestionResults, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(r => new { r.PollId, r.QuestionId, r.CandidateMemberId });
        builder.Property(r => r.AverageScore).HasPrecision(SkillRatingConstants.ValuePrecision, SkillRatingConstants.ValueScale);
        builder.HasIndex(r => r.CandidateMemberId);
    }
}
