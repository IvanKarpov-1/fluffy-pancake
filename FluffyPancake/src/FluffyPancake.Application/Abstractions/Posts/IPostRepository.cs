using FluffyPancake.Domain.Entities.Posts;

namespace FluffyPancake.Application.Abstractions.Posts;

/// <summary>Write side: loads tracked entities and stages new ones. Saving goes through <see cref="IUnitOfWork"/>.</summary>
public interface IPostRepository
{
    void Add(PostBase post);

    Task<TPost?> GetByNumberAsync<TPost>(int number, CancellationToken ct = default) where TPost : PostBase;
}