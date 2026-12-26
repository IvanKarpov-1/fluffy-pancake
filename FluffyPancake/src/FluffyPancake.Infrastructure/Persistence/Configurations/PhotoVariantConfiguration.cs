using FluffyPancake.Domain.Entities.Files;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluffyPancake.Infrastructure.Persistence.Configurations;

public sealed class PhotoVariantConfiguration : IEntityTypeConfiguration<PhotoVariant>
{
    public void Configure(EntityTypeBuilder<PhotoVariant> builder)
    {
        builder.ToTable("PhotoVariants");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Kind).HasConversion<string>().HasMaxLength(32);
        builder.Property(v => v.Path).HasMaxLength(1024).IsRequired();
        builder.Property(v => v.ContentType).HasMaxLength(100).IsRequired();
        builder.HasIndex(v => new { v.PhotoId, v.Kind }).IsUnique();
    }
}
