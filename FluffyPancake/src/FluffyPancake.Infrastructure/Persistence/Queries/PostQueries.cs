using FluffyPancake.Application.Abstractions.Files;
using FluffyPancake.Application.Abstractions.Posts;
using FluffyPancake.Application.Features.Posts;
using FluffyPancake.Application.Features.Posts.DTOs;
using FluffyPancake.Domain.Common.Enums;
using FluffyPancake.Domain.Entities.Posts;
using Microsoft.EntityFrameworkCore;

namespace FluffyPancake.Infrastructure.Persistence.Queries;

public sealed class PostQueries(AppDbContext db, IFileStorage storage) : IPostQueries
{
    public async Task<IReadOnlyList<PostResponse>> GetFeedAsync(
        PostKind? kind, int skip, int take, CancellationToken ct = default)
    {
        var query = WithKindData();
        if (kind is { } k) query = query.Where(p => p.Kind == k);

        var posts = await query
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Number)
            .Skip(skip)
            .Take(take)
            .ToListAsync(ct);

        return posts.Select(p => p.ToResponse(storage)).ToList();
    }

    public async Task<PostResponse?> GetByNumberAsync(int number, CancellationToken ct = default)
    {
        var post = await WithKindData().FirstOrDefaultAsync(p => p.Number == number, ct);
        return post?.ToResponse(storage);
    }

    /// <summary>
    /// One SQL query over the Posts table; EF materializes each row as its concrete subclass.
    /// Add an Include here when a new kind has navigations its response needs.
    /// </summary>
    private IQueryable<PostBase> WithKindData() => db.Posts
        .AsNoTracking()
        .Include(p => ((PostPhotograph)p).Image)
        .ThenInclude(i => i.Variants);
}