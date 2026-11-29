using FluffyPancake.Application.Features.Auth.DTOs;
using FluffyPancake.Domain.Common;

namespace FluffyPancake.Application.Features.Auth;

public interface IAuthService
{
    Task<Result<LoginResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
}