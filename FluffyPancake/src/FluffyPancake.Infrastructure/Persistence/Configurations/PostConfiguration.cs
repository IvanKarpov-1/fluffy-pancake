using FluffyPancake.Application.Features.Posts;
using FluffyPancake.Domain.Common.Enums;
using FluffyPancake.Domain.Entities.Posts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluffyPancake.Infrastructure.Persistence.Configurations;

public sealed class PostConfiguration : IEntityTypeConfiguration<PostBase>
{
    public void Configure(EntityTypeBuilder<PostBase> builder)
    {
        builder.ToTable("Posts");
        builder.HasKey(p => p.Id);

        // Kind doubles as the TPH discriminator. Add a HasValue line for every new kind.
        builder.Property(p => p.Kind).HasConversion<string>().HasMaxLength(32);
        builder.HasDiscriminator(p => p.Kind)
            .HasValue<PostWriting>(PostKind.Writing)
            .HasValue<PostPhotograph>(PostKind.Photograph);

        builder.Property(p => p.Number).UseIdentityAlwaysColumn();
        builder.HasIndex(p => p.Number).IsUnique();

        builder.Property(p => p.Title).HasMaxLength(PostErrors.TitleMaxLength).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(1000);

        builder.HasIndex(p => new { p.Kind, p.CreatedAt });
        builder.HasIndex(p => p.CreatedAt);

        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}

public sealed class PostWritingConfiguration : IEntityTypeConfiguration<PostWriting>
{
    public void Configure(EntityTypeBuilder<PostWriting> builder)
    {
        builder.Property(p => p.Content).IsRequired();
    }
}

public sealed class PostPhotographConfiguration : IEntityTypeConfiguration<PostPhotograph>
{
    public void Configure(EntityTypeBuilder<PostPhotograph> builder)
    {
        builder.HasOne(p => p.Image)
            .WithMany()
            .HasForeignKey(p => p.ImageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.Location).HasMaxLength(200);
    }
}