using System.Text.Json.Serialization;

namespace FluffyPancake.Application.Features.Posts.DTOs;

/// <summary>
/// Polymorphic response: serialized with a <c>"kind"</c> discriminator so the client can tell kinds apart
/// in a mixed list. Adding a kind = one more <see cref="JsonDerivedTypeAttribute"/>.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(PostWritingResponse), "writing")]
[JsonDerivedType(typeof(PostPhotographResponse), "photograph")]
public abstract record PostResponse(
    Guid Id,
    int Number,
    string Title,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public sealed record PostWritingResponse(
    Guid Id,
    int Number,
    string Title,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string Content,
    int ReadingTimeMinutes
) : PostResponse(Id, Number, Title, Description, CreatedAt, UpdatedAt);

public sealed record PostPhotographResponse(
    Guid Id,
    int Number,
    string Title,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    PhotoResponse Image,
    DateTime? TakenAt,
    string? Location
) : PostResponse(Id, Number, Title, Description, CreatedAt, UpdatedAt);

/// <summary>
/// The public versions of a photo. <see cref="Width"/> and <see cref="Height"/> are the original's, as displayed
/// (after EXIF orientation): use them for the aspect ratio. The original file itself is private and not listed.
/// </summary>
public sealed record PhotoResponse(
    Guid Id,
    int Width,
    int Height,
    PhotoVariantResponse Display,
    PhotoVariantResponse Thumbnail
);

/// <summary>One stored size. The thumbnail is a centre crop, so its aspect ratio can differ from the original's.</summary>
public sealed record PhotoVariantResponse(string Url, int Width, int Height);