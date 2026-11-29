namespace FluffyPancake.Application.Abstractions.Auth;

public sealed record AuthUser(string Id, string Email, IReadOnlyList<string> Roles);