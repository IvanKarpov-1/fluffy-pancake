using FluffyPancake.Domain.Common.Enums;

namespace FluffyPancake.Domain.Entities.Posts;

public sealed class PostWriting() : PostBase(PostKind.Writing)
{
    /// <summary>Markdown body.</summary>
    public required string Content { get; set; }

    public int ReadingTimeMinutes { get; set; }
}