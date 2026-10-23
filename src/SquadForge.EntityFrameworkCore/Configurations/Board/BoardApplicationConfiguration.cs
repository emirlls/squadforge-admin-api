using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Board;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Board;

public class BoardApplicationConfiguration : IEntityTypeConfiguration<BoardApplication>
{
    public void Configure(EntityTypeBuilder<BoardApplication> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.BoardApplications, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(a => a.DisplayName).IsRequired().HasMaxLength(TeamConstants.DisplayNameMaxLength);
        builder.Property(a => a.Message).HasMaxLength(BoardConstants.MessageMaxLength);
        builder.Property(a => a.ContactPhone).HasMaxLength(BoardConstants.ContactPhoneMaxLength);
        builder.Ignore(a => a.IsPending);

        // One application per player per listing; applying again updates it.
        builder.HasIndex(a => new { a.ListingId, a.ApplicantUserId }).IsUnique();
        builder.HasIndex(a => a.ApplicantUserId);
    }
}
