using FluffyPancake.Domain.Common;

namespace FluffyPancake.Domain.Entities.Files;

public class FileBase : BasicEntity
{
    public required string Path { get; set; }
    public required string Name { get; set; }
    public required string Extension { get; set; }
    public decimal Size { get; set; }
}