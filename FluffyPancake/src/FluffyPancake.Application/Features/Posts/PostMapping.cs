using System.Diagnostics;
using FluffyPancake.Application.Abstractions.Files;
using FluffyPancake.Application.Features.Posts.DTOs;
using FluffyPancake.Domain.Entities.Files;
using FluffyPancake.Domain.Entities.Posts;

namespace FluffyPancake.Application.Features.Posts;

/// <summary>
/// Single place that turns any post entity into its response DTO.
/// Shared by the kind services (after a write) and the feed query (after a read).
/// Photographs need <see cref="Photo.Variants"/> loaded; <paramref name="storage"/> turns their paths into URLs.
/// </summary>
public static class PostMapping
{
    public static PostResponse ToResponse(this PostBase post, IFileStorage storage) => post switch
    {
        Domain.Entities.Posts.PostWriting w => new PostWritingResponse(
            w.Id, w.Number, w.Title, w.Description, w.CreatedAt, w.UpdatedAt,
            w.Content, w.ReadingTimeMinutes),

        Domain.Entities.Posts.PostPhotograph p => new PostPhotographResponse(
            p.Id, p.Number, p.Title, p.Description, p.CreatedAt, p.UpdatedAt,
            p.Image.ToResponse(storage), p.TakenAt, p.Location),

        _ => throw new UnreachableException($"No response mapping for post type {post.GetType().Name}."),
    };

    private static PhotoResponse ToResponse(this Photo photo, IFileStorage storage) => new(
        photo.Id, photo.Width, photo.Height,
        photo.Variant(PhotoVariantKind.Display, storage),
        photo.Variant(PhotoVariantKind.Thumbnail, storage));

    private static PhotoVariantResponse Variant(this Photo photo, PhotoVariantKind kind, IFileStorage storage)
    {
        var variant = photo.Variants.FirstOrDefault(v => v.Kind == kind)
                      ?? throw new UnreachableException(
                          $"Photo {photo.Id} has no {kind} variant. Is Variants included in the query?");
        return new PhotoVariantResponse(storage.GetPublicUrl(variant.Path), variant.Width, variant.Height);
    }
}