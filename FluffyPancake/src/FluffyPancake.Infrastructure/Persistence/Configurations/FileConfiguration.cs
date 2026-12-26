using FluffyPancake.Domain.Entities.Files;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluffyPancake.Infrastructure.Persistence.Configurations;

public sealed class FileConfiguration : IEntityTypeConfiguration<FileBase>
{
    public void Configure(EntityTypeBuilder<FileBase> builder)
    {
        builder.HasDiscriminator<string>("Kind")
            .HasValue<FileBase>("file")
            .HasValue<Photo>("photo");
        
        builder.HasKey(f => f.Id);

        builder.Property(f => f.Path).HasMaxLength(1024).IsRequired();
        builder.Property(f => f.Name).HasMaxLength(255).IsRequired();
        builder.Property(f => f.Extension).HasMaxLength(16).IsRequired();
        builder.Property(f => f.ContentType).HasMaxLength(100).IsRequired();

        // No global soft-delete filter here on purpose: posts have a required reference to their image,
        // and filtering the principal would silently drop those posts from queries.
    }
}