namespace FluffyPancake.Application.Features.Auth.DTOs;

public sealed record LoginResponse(string Token, DateTime ExpiresAtUtc);