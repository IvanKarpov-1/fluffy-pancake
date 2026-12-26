using FluffyPancake.Application.Features.Files.DTOs;
using FluffyPancake.Domain.Common;

namespace FluffyPancake.Application.Features.Files;

/// <summary>The file type as detected from its first bytes. <see cref="Extension"/> includes the dot.</summary>
public sealed record DetectedFileType(string Extension, string ContentType);

/// <summary>
/// Checks size and detects the real file type by its signature (magic bytes).
/// The client's file name and content type are ignored: both are trivial to fake.
/// </summary>
public static class PhotoValidator
{
    public const long MaxFileSize = 50 * 1024 * 1024;
    
    /// <summary>Files per upload request. Together with <see cref="MaxFileSize"/> this caps the request body.</summary>
    public const int MaxFiles = 50;

    /// <summary>
    /// Width × height cap, checked from the header before decoding. A small file can still decode into a huge
    /// image (a "decompression bomb"); 100 MP is above any current camera and about 400 MB once decoded.
    /// </summary>
    public const long MaxPixels = 100_000_000;

    private sealed record FileType(DetectedFileType Detected, byte[] Signature);

    private static readonly FileType[] SupportedTypes =
    [
        new(new DetectedFileType(".png", "image/png"), [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]),
        new(new DetectedFileType(".jpg", "image/jpeg"), [0xFF, 0xD8, 0xFF]),
    ];

    private static readonly int HeaderLength = SupportedTypes.Max(t => t.Signature.Length);

    public static async Task<Result<DetectedFileType>> ValidateAsync(FileUpload file, CancellationToken ct = default)
    {
        if (file.Size <= 0) return (Errors)FileErrors.Empty;
        if (file.Size > MaxFileSize) return (Errors)FileErrors.TooLarge;
        if (!file.FileStream.CanSeek) return (Errors)FileErrors.StreamNotSeekable;

        var header = new byte[HeaderLength];
        var read = await file.FileStream.ReadAtLeastAsync(header, HeaderLength, throwOnEndOfStream: false, ct);
        file.FileStream.Position = 0;

        var match = SupportedTypes.FirstOrDefault(t =>
            read >= t.Signature.Length && header.AsSpan(0, t.Signature.Length).SequenceEqual(t.Signature));

        return match is null ? (Errors)FileErrors.UnsupportedType : match.Detected;
    }
}
