using FluffyPancake.Application.Abstractions.Posts;
using FluffyPancake.Application.Features.Posts.DTOs;
using FluffyPancake.Domain.Common;
using FluffyPancake.Domain.Common.Enums;

namespace FluffyPancake.Application.Features.Posts;

public sealed class PostFeedService(IPostQueries queries) : IPostFeedService
{
    public const int MaxTake = 50;

    public async Task<Result<IReadOnlyList<PostResponse>>> GetFeedAsync(
        PostKind? kind, int skip, int take, CancellationToken ct = default)
    {
        skip = Math.Max(0, skip);
        take = Math.Clamp(take, 1, MaxTake);

        var feed = await queries.GetFeedAsync(kind, skip, take, ct);
        return new Result<IReadOnlyList<PostResponse>>(feed);
    }

    public async Task<Result<PostResponse>> GetByNumberAsync(int number, CancellationToken ct = default)
    {
        var post = await queries.GetByNumberAsync(number, ct);
        if (post is null) return (Errors)PostErrors.NotFound;
        return post;
    }
}