using FluffyPancake.Application.Features.Posts.DTOs;
using FluffyPancake.Domain.Common.Enums;

namespace FluffyPancake.Application.Abstractions.Posts;

/// <summary>Read side: returns ready-to-serve DTOs across all post kinds.</summary>
public interface IPostQueries
{
    /// <summary>Newest first. <paramref name="kind"/> = null returns every kind mixed together.</summary>
    Task<IReadOnlyList<PostResponse>> GetFeedAsync(PostKind? kind, int skip, int take, CancellationToken ct = default);

    Task<PostResponse?> GetByNumberAsync(int number, CancellationToken ct = default);
}