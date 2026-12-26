using System.ComponentModel.DataAnnotations;

namespace FluffyPancake.Infrastructure.Files;

public class FileStorageOptions
{
    public const string Section = "FileStorage";
    [Required] public string PublicRootPath { get; init; } = "";
    [Required] public string PrivateRootPath { get; init; } = "";
    [Required] public string PublicBaseUrl { get; init; } = "";
}