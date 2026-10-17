using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.Matches;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.Matches;

public class MatchConfiguration : IEntityTypeConfiguration<Match>
{
    public void Configure(EntityTypeBuilder<Match> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.Matches, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(m => m.InvitationToken).IsRequired().HasMaxLength(MatchConstants.InvitationTokenMaxLength);
        builder.Property(m => m.VenueName).HasMaxLength(MatchConstants.VenueNameMaxLength);
        builder.Property(m => m.VenueAddress).HasMaxLength(MatchConstants.VenueAddressMaxLength);
        builder.Property(m => m.Notes).HasMaxLength(MatchConstants.NotesMaxLength);
        builder.Property(m => m.CancellationReason).HasMaxLength(MatchConstants.CancellationReasonMaxLength);

        // Venue is a value object assembled from the venue_* columns.
        builder.Ignore(m => m.Venue);

        builder.HasMany(m => m.Participants)
            .WithOne()
            .HasForeignKey(p => p.MatchId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(m => m.Participants).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(m => m.InvitationToken).IsUnique();
        builder.HasIndex(m => new { m.HomeTeamId, m.Status });
        builder.HasIndex(m => new { m.AwayTeamId, m.Status });
    }
}
