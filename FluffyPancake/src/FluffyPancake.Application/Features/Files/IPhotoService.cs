using FluffyPancake.Application.Features.Files.DTOs;
using FluffyPancake.Domain.Common;

namespace FluffyPancake.Application.Features.Files;

public interface IPhotoService
{
    Task<Result<IReadOnlyList<FileResponse>>> UploadManyAsync(IReadOnlyList<FileUpload> files, CancellationToken ct = default);
}