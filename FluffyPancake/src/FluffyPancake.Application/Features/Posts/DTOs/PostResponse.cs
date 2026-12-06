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
    string ImagePath,
    DateTime? TakenAt,
    string? Location
) : PostResponse(Id, Number, Title, Description, CreatedAt, UpdatedAt);