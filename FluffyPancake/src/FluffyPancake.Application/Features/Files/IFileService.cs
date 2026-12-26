using FluffyPancake.Domain.Common;

namespace FluffyPancake.Application.Features.Files;

/// <summary>Operations that work the same for every file type. Uploads are per type (see <see cref="IPhotoService"/>).</summary>
public interface IFileService
{
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
