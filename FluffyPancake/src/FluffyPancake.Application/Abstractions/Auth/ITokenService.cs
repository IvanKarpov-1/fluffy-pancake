namespace FluffyPancake.Application.Abstractions.Auth;

public interface ITokenService
{
    AccessToken CreateAccessToken(AuthUser user);
}