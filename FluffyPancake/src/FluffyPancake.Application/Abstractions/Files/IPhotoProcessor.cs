using FluffyPancake.Application.Features.Files;

namespace FluffyPancake.Application.Abstractions.Files;

/// <summary><paramref name="TakenAt"/> is the camera's wall-clock time (EXIF has no time zone), <see cref="DateTimeKind.Unspecified"/>.</summary>
public sealed record PhotoInfo(int Width, int Height, DateTime? TakenAt);

public sealed record ProcessedVariant(VariantSpec Spec, MemoryStream Content, int Width, int Height);

public interface IPhotoProcessor
{
    /// <summary>
    /// Reads the header and EXIF only, without decoding pixels. Cheap, so use it for the pixel limit check.
    /// Width and height are as displayed (after EXIF orientation). Null if the image cannot be read.
    /// </summary>
    Task<PhotoInfo?> IdentifyAsync(Stream source, CancellationToken ct = default);

    /// Decodes once, auto-orients, removes metadata, and produces every spec from that single image.
    Task<IReadOnlyList<ProcessedVariant>> CreateVariantsAsync(Stream source, IReadOnlyList<VariantSpec> specs,
        CancellationToken ct = default);
}