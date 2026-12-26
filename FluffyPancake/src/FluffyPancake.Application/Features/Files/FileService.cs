using FluffyPancake.Application.Abstractions;
using FluffyPancake.Application.Abstractions.Files;
using FluffyPancake.Domain.Common;
using FluffyPancake.Domain.Entities.Files;

namespace FluffyPancake.Application.Features.Files;

public sealed class FileService(
    IUnitOfWork unitOfWork,
    IFileStorage fileStorage,
    IFileRepository fileRepository
) : IFileService
{
    /// <summary>
    /// Hard delete: the row first, then the bytes on disk. If the disk step fails, the leftover files are
    /// unreferenced and harmless; the other order could leave a row pointing at files that are gone.
    /// </summary>
    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var file = await fileRepository.GetByIdAsync(id, ct);
        if (file is null) return (Errors)FileErrors.NotFound;
        if (await fileRepository.IsInUseAsync(id, ct)) return (Errors)FileErrors.InUse;

        var stored = StoredPaths(file).ToList();

        fileRepository.Remove(file);
        await unitOfWork.SaveChangesAsync(ct);

        foreach (var (path, visibility) in stored)
            await fileStorage.DeleteAsync(path, visibility, CancellationToken.None);

        return Result.Ok();
    }

    /// <summary>Every file on disk that belongs to the entity. Add a case when a new file type stores more than one.</summary>
    private static IEnumerable<(string Path, FileVisibility Visibility)> StoredPaths(FileBase file) => file switch
    {
        // The original is private (it keeps its metadata); the variants are public.
        Photo photo => photo.Variants
            .Select(v => (v.Path, FileVisibility.Public))
            .Prepend((photo.Path, FileVisibility.Private)),

        // Plain files (rows from before photos existed) were stored publicly.
        _ => [(file.Path, FileVisibility.Public)],
    };
}
