using System.Diagnostics;
using FluffyPancake.Application.Features.Posts.DTOs;
using FluffyPancake.Domain.Entities.Posts;

namespace FluffyPancake.Application.Features.Posts;

/// <summary>
/// Single place that turns any post entity into its response DTO.
/// Shared by the kind services (after a write) and the feed query (after a read).
/// </summary>
public static class PostMapping
{
    public static PostResponse ToResponse(this PostBase post) => post switch
    {
        Domain.Entities.Posts.PostWriting w => new PostWritingResponse(
            w.Id, w.Number, w.Title, w.Description, w.CreatedAt, w.UpdatedAt,
            w.Content, w.ReadingTimeMinutes),

        Domain.Entities.Posts.PostPhotograph p => new PostPhotographResponse(
            p.Id, p.Number, p.Title, p.Description, p.CreatedAt, p.UpdatedAt,
            p.Image.Path, p.TakenAt, p.Location),

        _ => throw new UnreachableException($"No response mapping for post type {post.GetType().Name}."),
    };
}