using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Polls;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Polls;

public class PollQuestionConfiguration : IEntityTypeConfiguration<PollQuestion>
{
    public void Configure(EntityTypeBuilder<PollQuestion> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.PollQuestions, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(q => q.Title).HasMaxLength(PollConstants.QuestionTitleMaxLength);
    }
}
