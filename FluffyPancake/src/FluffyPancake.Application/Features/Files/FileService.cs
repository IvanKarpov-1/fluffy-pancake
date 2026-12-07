using System.Diagnostics;
using FluffyPancake.Application.Abstractions;
using FluffyPancake.Application.Abstractions.Files;
using FluffyPancake.Application.Features.Files.DTOs;
using FluffyPancake.Domain.Common;
using FluffyPancake.Domain.Entities.Files;

namespace FluffyPancake.Application.Features.Files;

public sealed class FileService(
    IFileStorage fileStorage,
    IFileRepository fileRepository,
    IUnitOfWork unitOfWork,
    TimeProvider time
) : IFileService
{
    private const int NameMaxLength = 255;

    public async Task<Result<FileResponse>> UploadAsync(FileUpload file, CancellationToken ct = default)
    {
        var validation = await FileValidator.ValidateAsync(file, ct);
        if (validation is Errors errors) return errors;
        if (validation is not DetectedFileType type) throw new UnreachableException("Result has no value.");

        var storedName = Guid.NewGuid().ToString();
        var path = await fileStorage.SaveAsync(file.FileStream, storedName, type.Extension, ct);

        var entity = new FileBase
        {
            Path = path,
            Name = DisplayName(file.FileName, storedName + type.Extension),
            Extension = type.Extension,
            ContentType = type.ContentType,
            Size = file.Size,
            CreatedAt = time.GetUtcNow().UtcDateTime,
        };

        fileRepository.Add(entity);

        try
        {
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch
        {
            // Don't leave a file on disk that no row points to.
            await fileStorage.DeleteAsync(path, CancellationToken.None);
            throw;
        }

        return new FileResponse(entity.Id, fileStorage.GetPublicUrl(path), entity.Name);
    }

    /// <summary>The client's file name, used for display only. Never part of the stored path.</summary>
    private static string DisplayName(string clientFileName, string fallback)
    {
        var name = Path.GetFileName(clientFileName).Trim();
        if (string.IsNullOrEmpty(name)) return fallback;
        return name.Length <= NameMaxLength ? name : name[..NameMaxLength];
    }
}
