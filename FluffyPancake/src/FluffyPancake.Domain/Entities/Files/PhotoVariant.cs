namespace FluffyPancake.Domain.Entities.Files;

public enum PhotoVariantKind
{
    Thumbnail,
    Display
}

public class PhotoVariant
{
    public Guid Id { get; set; }
    public Guid PhotoId { get; set; }
    public PhotoVariantKind Kind { get; set; }
    public required string Path { get; set; }
    public required string ContentType { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public long Size { get; set; }
}