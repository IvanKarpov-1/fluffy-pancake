namespace FluffyPancake.Application.Features.Posts.DTOs;

/// <summary>Fields every post kind accepts. Used for both create and update.</summary>
public abstract record PostRequest(string Title, string? Description);

public sealed record PostWritingRequest(string Title, string? Description, string Content)
    : PostRequest(Title, Description);

public sealed record PostPhotographRequest(
    string Title,
    string? Description,
    Guid ImageId,
    DateTime? TakenAt,
    string? Location
) : PostRequest(Title, Description);