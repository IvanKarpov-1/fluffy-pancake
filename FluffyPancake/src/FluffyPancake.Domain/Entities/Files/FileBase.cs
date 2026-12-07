using FluffyPancake.Domain.Common;

namespace FluffyPancake.Domain.Entities.Files;

public class FileBase : BaseEntity
{
    public required string Path { get; set; }
    public required string Name { get; set; }
    public required string Extension { get; set; }
    public required string ContentType { get; set; }
    public long Size { get; set; }
}