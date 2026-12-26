using FluffyPancake.Application.Abstractions.Files;
using FluffyPancake.Domain.Entities.Files;
using FluffyPancake.Domain.Entities.Posts;
using Microsoft.EntityFrameworkCore;

namespace FluffyPancake.Infrastructure.Persistence.Repositories;

public sealed class FileRepository(AppDbContext db) : IFileRepository
{
    public Task<FileBase?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => db.Files
            .Include(f => ((Photo)f).Variants)
            .FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted, ct);

    public Task<Photo?> GetPhotoByIdAsync(Guid id, CancellationToken ct = default)
        => db.Files.OfType<Photo>().Include(p => p.Variants).FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, ct);

    public void Add(FileBase file) => db.Files.Add(file);

    public Task<bool> IsInUseAsync(Guid id, CancellationToken ct = default)
        => db.Posts.IgnoreQueryFilters().OfType<PostPhotograph>().AnyAsync(p => p.ImageId == id, ct);

    public void Remove(FileBase file) => db.Files.Remove(file);
}
