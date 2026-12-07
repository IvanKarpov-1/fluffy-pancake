using FluffyPancake.Domain.Entities.Files;

namespace FluffyPancake.Application.Abstractions.Files;

/// <summary>Stages file rows. Saving goes through <see cref="IUnitOfWork"/>, like posts.</summary>
public interface IFileRepository
{
    Task<FileBase?> GetByIdAsync(Guid id, CancellationToken ct = default);
    void Add(FileBase file);
}
