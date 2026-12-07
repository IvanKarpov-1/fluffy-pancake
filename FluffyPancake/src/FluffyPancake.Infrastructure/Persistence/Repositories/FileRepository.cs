using FluffyPancake.Application.Abstractions.Files;
using FluffyPancake.Domain.Entities.Files;
using Microsoft.EntityFrameworkCore;

namespace FluffyPancake.Infrastructure.Persistence.Repositories;

public sealed class FileRepository(AppDbContext db) : IFileRepository
{
    public Task<FileBase?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => db.Files.FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted, ct);

    public void Add(FileBase file) => db.Files.Add(file);
}
