using FluffyPancake.Domain.Common;

namespace FluffyPancake.Application.Features.Auth;

public static class AuthErrors
{
    public static readonly Error InvalidCredentials =
        new("Auth.InvalidCredentials", "Email or password is incorrect.", ErrorType.Unauthorized);

    public static readonly Error EmailTaken =
        Error.Conflict("Auth.EmailTaken", "An account with this email already exists.");
}