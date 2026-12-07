using FluffyPancake.Domain.Common;

namespace FluffyPancake.Application.Features.Files;

public static class FileErrors
{
    public static readonly Error Empty =
        Error.Validation("Files.Empty", "The file is empty.");

    public static readonly Error TooLarge =
        Error.Validation("Files.TooLarge", $"The file must be at most {FileValidator.MaxFileSize / (1024 * 1024)} MB.");

    public static readonly Error UnsupportedType =
        Error.Validation("Files.UnsupportedType", "Only JPEG and PNG images are supported.");

    public static readonly Error StreamNotSeekable =
        Error.Failure("Files.StreamNotSeekable", "The upload stream must support seeking.");
}
