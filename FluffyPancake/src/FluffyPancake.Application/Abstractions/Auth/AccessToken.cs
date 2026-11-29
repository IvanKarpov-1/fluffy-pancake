namespace FluffyPancake.Application.Abstractions.Auth;

public sealed record AccessToken(string Token, DateTime ExpiresAtUtc);