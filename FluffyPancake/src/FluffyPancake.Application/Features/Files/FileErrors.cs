using FluffyPancake.Domain.Common;

namespace FluffyPancake.Application.Features.Files;

public static class FileErrors
{
    public static readonly Error NotFound =
        Error.NotFound("Files.NotFound", "The file does not exist.");

    public static readonly Error InUse =
        Error.Conflict("Files.InUse",
            "The file is used by a post (deleted posts included, since they can be restored). Remove it from the post first.");

    public static readonly Error Empty =
        Error.Validation("Files.Empty", "The file is empty.");

    public static readonly Error NoFiles =
        Error.Validation("Files.NoFiles", "Send at least one file.");

    public static readonly Error TooMany =
        Error.Validation("Files.TooMany", $"Send at most {PhotoValidator.MaxFiles} files at once.");

    public static readonly Error TooLarge =
        Error.Validation("Files.TooLarge", $"The file must be at most {PhotoValidator.MaxFileSize / (1024 * 1024)} MB.");

    public static readonly Error TooManyPixels =
        Error.Validation("Files.TooManyPixels",
            $"The image must be at most {PhotoValidator.MaxPixels / 1_000_000} megapixels.");

    public static readonly Error Unreadable =
        Error.Validation("Files.Unreadable", "The image is damaged or could not be read.");

    public static readonly Error UnsupportedType =
        Error.Validation("Files.UnsupportedType", "Only JPEG and PNG images are supported.");

    public static readonly Error StreamNotSeekable =
        Error.Failure("Files.StreamNotSeekable", "The upload stream must support seeking.");
}
