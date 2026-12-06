using FluffyPancake.Domain.Common;

namespace FluffyPancake.Application.Features.Posts;

public static class PostErrors
{
    public const int TitleMaxLength = 200;

    public static readonly Error NotFound =
        Error.NotFound("Posts.NotFound", "The post does not exist.");

    public static readonly Error TitleRequired =
        Error.Validation("Posts.TitleRequired", "Title is required.");

    public static readonly Error TitleTooLong =
        Error.Validation("Posts.TitleTooLong", $"Title must be at most {TitleMaxLength} characters.");

    public static readonly Error ContentRequired =
        Error.Validation("Posts.ContentRequired", "Content is required.");

    public static readonly Error ImageNotFound =
        Error.Validation("Posts.ImageNotFound", "The referenced image does not exist.");
}