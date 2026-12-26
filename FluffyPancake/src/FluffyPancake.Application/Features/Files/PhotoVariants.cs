using FluffyPancake.Domain.Entities.Files;

namespace FluffyPancake.Application.Features.Files;

public sealed record VariantSpec(PhotoVariantKind Kind, int Width, int Height, bool Crop);

public static class PhotoVariants
{
    public static readonly VariantSpec Thumbnail = new(PhotoVariantKind.Thumbnail, 600, 600, Crop: true);
    public static readonly VariantSpec Display = new(PhotoVariantKind.Display, 2048, 2048, Crop: false);

    public static readonly IReadOnlyList<VariantSpec> All = [Thumbnail, Display];
}