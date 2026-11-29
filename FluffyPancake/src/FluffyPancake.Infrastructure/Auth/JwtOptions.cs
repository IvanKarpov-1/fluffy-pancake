using System.ComponentModel.DataAnnotations;

namespace FluffyPancake.Infrastructure.Auth;

public class JwtOptions
{
    public const string Section = "Jwt";
    [Required] public string Issuer { get; init; } = "";
    [Required] public string Audience { get; init; } = "";
    [Required, MinLength(32)] public string Key { get; init; } = "";
    [Range(1, 1440)] public int ExpiryMinutes { get; init; } = 15;
}