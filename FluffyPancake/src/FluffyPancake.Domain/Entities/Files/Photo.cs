namespace FluffyPancake.Domain.Entities.Files;

public class Photo : FileBase
{
    public int Width { get; set; }
    public int Height { get; set; }
    public DateTime? TakenAt { get; set; }
    public List<PhotoVariant> Variants { get; } = [];
}