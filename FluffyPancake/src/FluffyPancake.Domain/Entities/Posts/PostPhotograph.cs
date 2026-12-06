using FluffyPancake.Domain.Common.Enums;
using FluffyPancake.Domain.Entities.Files;

namespace FluffyPancake.Domain.Entities.Posts;

public sealed class PostPhotograph() : PostBase(PostKind.Photograph)
{
    public Guid ImageId { get; set; }
    public FileBase Image { get; set; } = null!;

    public DateTime? TakenAt { get; set; }
    public string? Location { get; set; }
}