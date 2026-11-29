using FluffyPancake.Application.Abstractions.Auth;
using FluffyPancake.Application.Features.Auth.DTOs;
using FluffyPancake.Domain.Common;

namespace FluffyPancake.Application.Features.Auth;

public sealed class AuthService(
    IIdentityService identityService,
    ITokenService tokenService
) : IAuthService
{
    public async Task<Result<LoginResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var created = await identityService.CreateUserAsync(request.Email, request.Password, ct);
        return created switch
        {
            AuthUser user => ToResponse(tokenService.CreateAccessToken(user)),
            Errors errors => errors,
            _ => Errors.Of(Error.Failure("", "")),
        };
    }

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await identityService.ValidateCredentialsAsync(request.Email, request.Password, ct);
        if (user is null) return (Errors)AuthErrors.InvalidCredentials;
        return ToResponse(tokenService.CreateAccessToken(user));
    }

    private static LoginResponse ToResponse(AccessToken token) => new(token.Token, token.ExpiresAtUtc);
}