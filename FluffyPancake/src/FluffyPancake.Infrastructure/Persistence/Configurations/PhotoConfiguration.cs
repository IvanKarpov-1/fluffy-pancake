using FluffyPancake.Domain.Entities.Files;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluffyPancake.Infrastructure.Persistence.Configurations;

public sealed class PhotoConfiguration : IEntityTypeConfiguration<Photo>
{
    public void Configure(EntityTypeBuilder<Photo> builder)
    {
        // EXIF capture time is the camera's wall clock with no zone: keep it as-is rather than pretend it is UTC.
        builder.Property(p => p.TakenAt).HasColumnType("timestamp without time zone");

        builder.HasMany(p => p.Variants)
            .WithOne()
            .HasForeignKey(v => v.PhotoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
