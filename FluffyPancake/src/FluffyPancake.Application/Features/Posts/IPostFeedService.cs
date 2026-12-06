using FluffyPancake.Application.Features.Posts.DTOs;
using FluffyPancake.Domain.Common;
using FluffyPancake.Domain.Common.Enums;

namespace FluffyPancake.Application.Features.Posts;

/// <summary>Kind-agnostic reads: the mixed feed and lookup by number.</summary>
public interface IPostFeedService
{
    Task<Result<IReadOnlyList<PostResponse>>> GetFeedAsync(
        PostKind? kind, int skip, int take, CancellationToken ct = default);

    Task<Result<PostResponse>> GetByNumberAsync(int number, CancellationToken ct = default);
}