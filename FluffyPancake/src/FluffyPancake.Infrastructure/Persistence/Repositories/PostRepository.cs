using FluffyPancake.Application.Abstractions.Posts;
using FluffyPancake.Domain.Entities.Posts;
using Microsoft.EntityFrameworkCore;

namespace FluffyPancake.Infrastructure.Persistence.Repositories;

public sealed class PostRepository(AppDbContext db) : IPostRepository
{
    public void Add(PostBase post) => db.Posts.Add(post);

    public Task<TPost?> GetByNumberAsync<TPost>(int number, CancellationToken ct = default) where TPost : PostBase
        => db.Set<TPost>().FirstOrDefaultAsync(p => p.Number == number, ct);
}