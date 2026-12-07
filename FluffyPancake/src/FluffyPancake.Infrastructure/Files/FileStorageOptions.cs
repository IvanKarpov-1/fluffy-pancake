using System.ComponentModel.DataAnnotations;

namespace FluffyPancake.Infrastructure.Files;

public class FileStorageOptions
{
    public const string Section = "FileStorage";
    [Required] public string RootPath { get; init; } = "";
    [Required] public string PublicBaseUrl { get; init; } = "";
}