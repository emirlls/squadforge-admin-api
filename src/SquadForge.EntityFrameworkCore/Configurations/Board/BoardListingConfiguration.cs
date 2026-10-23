using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Board;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Board;

public class BoardListingConfiguration : IEntityTypeConfiguration<BoardListing>
{
    public void Configure(EntityTypeBuilder<BoardListing> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.BoardListings, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(l => l.Title).IsRequired().HasMaxLength(BoardConstants.TitleMaxLength);
        builder.Property(l => l.Description).HasMaxLength(BoardConstants.DescriptionMaxLength);
        builder.Property(l => l.Location).HasMaxLength(BoardConstants.LocationMaxLength);

        // The board of a city: open listings by expiry.
        builder.HasIndex(l => new { l.CityCode, l.ExpiresAt });
        builder.HasIndex(l => l.TeamId);
    }
}
