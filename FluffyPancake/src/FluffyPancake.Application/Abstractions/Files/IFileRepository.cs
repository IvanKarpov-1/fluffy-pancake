using FluffyPancake.Domain.Entities.Files;

namespace FluffyPancake.Application.Abstractions.Files;

public interface IFileRepository
{
    Task<FileBase?> GetByIdAsync(Guid id, CancellationToken ct = default);
}