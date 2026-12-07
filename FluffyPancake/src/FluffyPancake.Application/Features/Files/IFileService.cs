using FluffyPancake.Application.Features.Files.DTOs;
using FluffyPancake.Domain.Common;

namespace FluffyPancake.Application.Features.Files;

public interface IFileService
{
    Task<Result<FileResponse>> UploadAsync(FileUpload file, CancellationToken ct = default);
}