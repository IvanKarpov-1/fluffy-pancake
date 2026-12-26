using FluffyPancake.Domain.Entities.Files;

namespace FluffyPancake.Application.Abstractions.Files;

/// <summary>Stages file rows. Saving goes through <see cref="IUnitOfWork"/>, like posts.</summary>
public interface IFileRepository
{
    /// <summary>Tracked, with <see cref="Photo.Variants"/> loaded when the file is a photo.</summary>
    Task<FileBase?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Photo?> GetPhotoByIdAsync(Guid id, CancellationToken ct = default);
    void Add(FileBase file);

    /// <summary>True if any post points at the file, soft-deleted posts included (their foreign key still holds).</summary>
    Task<bool> IsInUseAsync(Guid id, CancellationToken ct = default);

    /// <summary>Stages a hard delete. A photo's variant rows go with it (cascade).</summary>
    void Remove(FileBase file);
}
