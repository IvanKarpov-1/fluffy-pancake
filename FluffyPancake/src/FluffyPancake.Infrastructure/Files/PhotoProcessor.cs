using System.Globalization;
using FluffyPancake.Application.Abstractions.Files;
using FluffyPancake.Application.Features.Files;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Metadata.Profiles.Exif;
using SixLabors.ImageSharp.Processing;

namespace FluffyPancake.Infrastructure.Files;

public sealed class PhotoProcessor : IPhotoProcessor
{
    private static readonly DecoderOptions Decoder = new()
    {
        MaxFrames = 1,
        ColorProfileHandling = ColorProfileHandling.Convert,
    };

    private static readonly WebpEncoder Encoder = new()
    {
        FileFormat = WebpFileFormatType.Lossy,
        Quality = 80,
        SkipMetadata = true
    };

    public async Task<PhotoInfo?> IdentifyAsync(Stream source, CancellationToken ct = default)
    {
        ImageInfo info;
        try
        {
            info = await Image.IdentifyAsync(Decoder, source, ct);
        }
        catch (ImageFormatException)
        {
            return null;
        }

        var exif = info.Metadata.ExifProfile;

        // Orientations 5-8 rotate by 90°, so the displayed image is the stored one turned on its side.
        var rotated = exif is not null
                      && exif.TryGetValue(ExifTag.Orientation, out var orientation)
                      && orientation.Value is >= ExifOrientationMode.LeftTop and <= ExifOrientationMode.LeftBottom;

        return new PhotoInfo(
            rotated ? info.Height : info.Width,
            rotated ? info.Width : info.Height,
            ReadTakenAt(exif));
    }

    /// <summary>
    /// EXIF DateTimeOriginal is the camera's local clock with no time zone, so it stays
    /// <see cref="DateTimeKind.Unspecified"/> (stored as <c>timestamp without time zone</c>).
    /// </summary>
    private static DateTime? ReadTakenAt(ExifProfile? exif)
    {
        if (exif is null || !exif.TryGetValue(ExifTag.DateTimeOriginal, out var value) || value.Value is null)
            return null;

        return DateTime.TryParseExact(value.Value.Trim('\0', ' '), "yyyy:MM:dd HH:mm:ss",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var takenAt)
            ? takenAt
            : null;
    }

    public async Task<IReadOnlyList<ProcessedVariant>> CreateVariantsAsync(Stream source,
        IReadOnlyList<VariantSpec> specs, CancellationToken ct = default)
    {
        using var image = await Image.LoadAsync(Decoder, source, ct);
        image.Mutate(x => x.AutoOrient());

        var results = new List<ProcessedVariant>(specs.Count);
        try
        {
            foreach (var spec in specs)
            {
                ct.ThrowIfCancellationRequested();

                using var variant = image.Clone(x => Resize(x, image.Size, spec));

                var content = new MemoryStream();
                results.Add(new ProcessedVariant(spec, content, variant.Width, variant.Height));
                await variant.SaveAsync(content, Encoder, ct);
                content.Position = 0;
            }
            
            return results;
        }
        catch
        {
            foreach (var r in results) await r.Content.DisposeAsync();
            throw;
        }
    }

    private static void Resize(IImageProcessingContext ctx, Size source, VariantSpec spec)
    {
        var target = spec.Crop ? CropTarget(source, spec) : FitTarget(source, spec);
        if (target == source) return;

        ctx.Resize(new ResizeOptions
        {
            Size = target,
            Mode = spec.Crop ? ResizeMode.Crop : ResizeMode.Max,
            Position = AnchorPositionMode.Center,
            Sampler = KnownResamplers.Lanczos3,
            Compand = true,
        });
    }

    /// <summary>
    /// Fill the box exactly, cropping the overflow. If the source is smaller than the box, shrink the
    /// box (same aspect) until it fits, so the image is never enlarged.
    /// </summary>
    private static Size CropTarget(Size source, VariantSpec spec)
    {
        var factor = Math.Min(1d, Math.Min(
            (double)source.Width / spec.Width,
            (double)source.Height / spec.Height));

        return new Size(
            Math.Max(1, (int)Math.Round(spec.Width * factor)),
            Math.Max(1, (int)Math.Round(spec.Height * factor)));
    }

    /// <summary>Fit inside the box, keeping the aspect ratio. Never enlarges.</summary>
    private static Size FitTarget(Size source, VariantSpec spec) =>
        source.Width <= spec.Width && source.Height <= spec.Height
            ? source
            : new Size(spec.Width, spec.Height);
}