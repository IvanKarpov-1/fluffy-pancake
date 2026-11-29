using FluffyPancake.Domain.Common;

namespace FluffyPancake.Application.Abstractions.Auth;

public interface IIdentityService
{
    Task<Result<AuthUser>> CreateUserAsync(string email, string password, CancellationToken ct = default);
    Task<AuthUser?> ValidateCredentialsAsync(string email, string password, CancellationToken ct = default);
    Task<Result> AddToRoleAsync(string userId, string role, CancellationToken ct = default);
}