using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SquadForge.Constants;
using SquadForge.Entities.ProfilePhotos;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace SquadForge.Configurations.ProfilePhotos;

public class ProfilePhotoConfiguration : IEntityTypeConfiguration<ProfilePhoto>
{
    public void Configure(EntityTypeBuilder<ProfilePhoto> builder)
    {
        builder.ToTable(SquadForgeDbProperties.DbTablePrefix + DatabaseConstants.Tables.ProfilePhotos, SquadForgeDbProperties.DbSchema);
        builder.ConfigureByConvention();

        builder.Property(p => p.BlobName).IsRequired().HasMaxLength(ProfilePhotoConstants.BlobNameMaxLength);

        // One photo per user; uploading again replaces it.
        builder.HasIndex(p => p.UserId).IsUnique();
    }
}
