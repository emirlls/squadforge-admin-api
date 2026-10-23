using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.ScorePredictions;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.ScorePredictions;

public class ScorePredictionConfiguration : IEntityTypeConfiguration<ScorePrediction>
{
    public void Configure(EntityTypeBuilder<ScorePrediction> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.ScorePredictions, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Ignore(p => p.IsSettled);

        // One prediction per member per match; predicting again updates it.
        builder.HasIndex(p => new { p.MatchId, p.TeamMemberId }).IsUnique();
        builder.HasIndex(p => new { p.TeamId, p.MatchId });
    }
}
